#!/usr/bin/env python3
"""
vb6_to_vbn.py — конвертер исходников Visual Basic 6.0 (StealthBot) в VB.NET (.NET 10).

  * .bas  -> Modules/Module <Name>.Partial.vb   (имя из Attribute VB_Name)
  * .cls  -> Classes/Class <Name>.Partial.vb    (Class_Initialize -> New, Class_Terminate -> Finalize)
  * .frm  -> Forms/Form <Name>.Partial.vb       (только код формы; дизайн-секция и OCX-контролы не переносятся)
  * Declare Function/Sub с Lib/Alias -> DllImport-обёртки
  * Long -> Integer, Integer -> Short, Variant -> Object, Any -> Object
  * vbNullString -> Global.VbNullString, MsgBox -> MessageBox.Show и т.д.

Это механическая подготовка базы портирования: компилируемость достигается
итеративно через dotnet build + ручную правку TODO-мест.
"""
import os, re, glob

SRC = "/workspace/src-vb6"
DST = "/workspace/src-vb-net"

def read(path):
    with open(path, 'rb') as f:
        data = f.read()
    for enc in ('cp1252', 'cp1251', 'latin-1'):
        try:
            return data.decode(enc)
        except Exception:
            continue
    return data.decode('latin-1')

def get_vb_name(path):
    m = re.search(r'Attribute VB_Name\s*=\s*"([^"]+)"', read(path))
    if m:
        return m.group(1)
    return os.path.splitext(os.path.basename(path))[0]

RE_DECLARE = re.compile(
    r'^(\s*(?:Public |Friend |Private )?)Declare\s+(Function|Sub)\s+([A-Za-z_]\w*)\s*'
    r'(?:Alias\s+"([^"]+)"\s*)?(lib_part)?', re.I)

def convert_declare(line, access, kind, rest):
    """rest — всё после 'Declare Sub/Function' (продолжения строк уже склеены)."""
    mname = re.match(r'([A-Za-z_]\w*)\s*(.*)$', rest, re.S)
    if not mname:
        return f"' TODO(parse) {line}"
    fname, after_name = mname.group(1), mname.group(2).strip()
    malias = re.match(r'Alias\s+"([^"]+)"\s*(.*)$', after_name, re.I | re.S)
    alias_pre = None
    if malias:
        alias_pre, after_name = malias.group(1), malias.group(2).strip()
    mlib = re.search(r'\bLib\s+"([^"]+)"', after_name, re.I)
    if not mlib:
        return f"' TODO(no-lib) {line}"
    libname = mlib.group(1)
    tail = after_name[mlib.end():].strip()
    malias2 = re.match(r'Alias\s+"([^"]+)"\s*(.*)$', tail, re.I | re.S)
    alias_post = None
    if malias2:
        alias_post, tail = malias2.group(1), malias2.group(2).strip()
    # теперь tail = (args) [As Type]
    margs = re.match(r'(\(.*\))\s*(As\s+.+)?$', tail, re.S)
    if margs:
        args, ret = margs.group(1), (margs.group(2) or '').strip()
    else:
        mret = re.match(r'(As\s+.+)$', tail, re.S)
        args = '()'
        ret = (mret.group(1) if mret else '')
    target = alias_pre or alias_post or fname
    acc = access.strip() or 'Public'
    if kind.lower() == 'sub':
        sig = f'{acc} Declare Sub {target}{args}'
    else:
        sig = f'{acc} Declare Function {target}{args}' + (f' {ret}' if ret else '')
    for pat, rep in TYPE_PAT:
        sig = pat.sub(rep, sig)
    return f"{sig}  '\\ VB6: Declare {kind} \"{fname}\" Lib \"{libname}\""

def strip_common_header(text):
    lines = text.splitlines()
    out = []
    i, n = 0, len(lines)
    while i < n:
        s = lines[i].strip().lower()
        if s.startswith('attribute vb_name'):
            i += 1; continue
        if re.match(r'^(begin vb\.|version\d*\s*=|guid &h)', s):
            # CommonHeader block: starts with 'Begin VB.Version = ...' ends with matching End
            depth = 0
            while i < n:
                ss = lines[i].strip().lower()
                if ss.startswith('begin'):
                    depth += 1
                elif ss == 'end' or ss.startswith('end'):
                    depth -= 1
                    if depth <= 0:
                        i += 1
                        break
                i += 1
            continue
        if s.startswith('begin property bag'):
            depth = 1; i += 1
            while i < n and depth > 0:
                ss = lines[i].strip().lower()
                if ss.startswith('begin'):
                    depth += 1
                elif ss.startswith('end'):
                    depth -= 1
                i += 1
            continue
        out.append(lines[i]); i += 1
    return "\n".join(out)

TYPE_PAT = [
    (re.compile(r'(?<!@)\bAs\s+Integer\b(?!@)', re.I), '@@SHORT@@'),
    (re.compile(r'\bAs\s+Long\b', re.I), 'As Integer'),
    (re.compile(r'@@SHORT@@'), 'As Short'),
    (re.compile(r'\bAs\s+Variant\b', re.I), 'As Object'),
    (re.compile(r'\bAs\s+Any\b', re.I), 'As Object'),
    (re.compile(r'\bAs\s+Currency\b', re.I), 'As Decimal'),
]

def convert_types(code):
    """VB6 Type ... End Type -> Structure ... End Structure (только вне комментариев)."""
    lines = code.split('\n')
    out = []
    for ln in lines:
        if not ln.lstrip().startswith("'"):
            ln = re.sub(r'^(\s*(?:Public|Private|Friend)\s+)Type\s+', r'\1Structure ', ln, flags=re.I)
            ln = re.sub(r'^(\s*)End\s+Type\b', r'\1End Structure', ln, flags=re.I)
        out.append(ln)
    return '\n'.join(out)

SIMPLE = [
    (re.compile(r'\bOption Base 0\b', re.I), ''),
    (re.compile(r'^\s*Option Explicit\s*$', re.I), '    Option Explicit On'),
    (re.compile(r'(?<![\w.])MsgBox\s*\(', re.I), 'MessageBox.Show('),
    (re.compile(r'\bvbCrLf\b'), 'Global.VbCrLf'),
    (re.compile(r'\bvbNewLine\b'), 'Global.VbNewLine'),
    (re.compile(r'\bvbNullString\b'), 'Global.VbNullString'),
    (re.compile(r'\bvbTab\b'), 'Global.VbTab'),
    (re.compile(r'\bvbCr\b'), 'Global.VbCr'),
    (re.compile(r'\bvbLf\b'), 'Global.VbLf'),
    (re.compile(r'\bvbBack\b'), 'Global.VbBack'),
    (re.compile(r'\bvbNullChar\b'), 'Global.VbNullChar'),
    (re.compile(r'\bvbUpperCase\b'), 'Global.VbUpperCase'),
    (re.compile(r'\bvbLowerCase\b'), 'Global.VbLowerCase'),
    (re.compile(r'\bDoEvents\b'), 'Application.DoEvents()'),
    (re.compile(r'\bDebug\.Print\s'), 'System.Diagnostics.Debug.WriteLine '),
]

def strip_class_header(text):
    # .cls/.frm: убрать блок VERSION 1.0 CLASS / BEGIN ... END (до Option Explicit или первого кода)
    m = re.match(r'\s*VERSION\s+[\d.]+\s+CLASS\s*', text, re.I)
    if not m:
        return text
    rest = text[m.end():]
    mb = re.match(r'\s*BEGIN\b.*?\nEND\b.*?\n', rest, re.I | re.S)
    if mb:
        rest = rest[mb.end():]
    return rest

def convert_code(code):
    code = re.sub(r'_\r\n', ' ', code)
    code = re.sub(r'_\n', ' \n', code)
    lines = code.split('\n')
    out = []
    for ln in lines:
        low = ln.strip().lower()
        if low.startswith('begin vb.') or low.startswith('object = {') or \
           low.startswith('control array') or re.match(r'^version\d*\s*=', low) or \
           low.startswith('guid &h') or low.startswith('attribute vb_'):
            continue
        mdec = re.match(r'^(\s*(?:Public |Friend |Private )?)Declare\s+(Function|Sub)\s+(.+)$', ln, re.I)
        if mdec:
            new = convert_declare(ln, mdec.group(1), mdec.group(2), mdec.group(3))
        else:
            new = ln
        is_comment = ln.lstrip().startswith("'")
        # разбиваем строку на сегменты вне кавычек; комментарии (' ...) тоже исключаем
        parts = re.split(r'("(?:[^"]|"")*"|\'.*$)', new)
        for idx in range(0, len(parts), 2):
            if is_comment:
                continue
            seg = parts[idx]
            for pat, rep in SIMPLE:
                seg = pat.sub(rep, seg)
            for pat, rep in TYPE_PAT:
                seg = pat.sub(rep, seg)
            parts[idx] = seg
        new = ''.join(parts)
        out.append(new)
    return convert_types('\n'.join(out))

HEADER_IMPORTS = '''Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

'''
FOOTER = '''
End Namespace
'''

CLASS_INIT = re.compile(r'(Private|Public|Friend)\s+Sub\s+Class_Initialize\s*\(', re.I)
CLASS_TERM = re.compile(r'(Private|Public|Friend)\s+Sub\s+Class_Terminate\s*\(', re.I)

def write_out(dest, wrapper_open, code, wrapper_close):
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    with open(dest, 'w', encoding='utf-8-sig') as f:
        f.write(HEADER_IMPORTS + wrapper_open + '\n' + code + '\n' + wrapper_close + FOOTER)

def convert_bas(path):
    name = get_vb_name(path)
    code = convert_code(strip_common_header(read(path)))
    dest = os.path.join(DST, 'Modules', f'Module {name}.Partial.vb')
    write_out(dest, f'Partial Module {name}', code, 'End Module')
    return dest

def convert_cls(path):
    name = get_vb_name(path)
    code = convert_code(strip_class_header(strip_common_header(read(path))))
    code = CLASS_INIT.sub(r'\1 Sub New(', code)
    code = CLASS_TERM.sub(r'Protected Overrides Sub Finalize(', code)
    dest = os.path.join(DST, 'Classes', f'Class {name}.Partial.vb')
    write_out(dest, f'Partial Class {name}', code, 'End Class')
    return dest

def extract_frm_code(path):
    raw = read(path)
    name = get_vb_name(path)
    mcode = re.search(r"(Option Explicit)", raw)
    if not mcode:
        mcode = re.search(r"\r?\n(Public|Private) (?:Declare|Sub|Function|Const)", raw)
    code = raw[mcode.start():] if mcode else ""
    return name, code

def convert_frm(path):
    name, code = extract_frm_code(path)
    code = convert_code(code)
    code = re.sub(r'^(.*Handles\s+.+)$', r"' TODO(missing-controls): \1", code, flags=re.M)
    dest = os.path.join(DST, 'Forms', f'Form {name}.Partial.vb')
    header = (f'Partial Public Class {name}\n'
              f'    Inherits Form\n'
              f"    '\\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent")
    write_out(dest, header, code, 'End Class')
    return dest

VBXPROJ = '''<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <RootNamespace>StealthBot</RootNamespace>
    <AssemblyName>StealthBot</AssemblyName>
    <UseWindowsForms>true</UseWindowsForms>
    <StartupObject>StealthBot.frmChat</StartupObject>
    <OptionExplicit>On</OptionExplicit>
    <OptionStrict>Off</OptionStrict>
    <OptionInfer>On</OptionInfer>
    <RemoveIntegerChecks>true</RemoveIntegerChecks>
    <EnableComHosting>false</EnableComHosting>
    <NoWarn>$(NoWarn);CA1416;CS8981</NoWarn>
    <!-- VB6-наследие: Winsock/MSComm/Timers — требуют замены на .NET-аналоги -->
  </PropertyGroup>

</Project>
'''

def write_vbproj():
    dest = os.path.join(DST, 'StealthBot.vbproj')
    with open(dest, 'w', encoding='utf-8') as f:
        f.write(VBXPROJ)
    return dest

def main():
    counts = {'bas': 0, 'cls': 0, 'frm': 0}
    for path in sorted(glob.glob(os.path.join(SRC, '*.bas'))):
        convert_bas(path); counts['bas'] += 1
    for path in sorted(glob.glob(os.path.join(SRC, '*.cls'))):
        convert_cls(path); counts['cls'] += 1
    for path in sorted(glob.glob(os.path.join(SRC, '*.frm'))):
        convert_frm(path); counts['frm'] += 1
    write_vbproj()
    print(f"Converted: {counts}, vbproj written")

if __name__ == '__main__':
    main()
