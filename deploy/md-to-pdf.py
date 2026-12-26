"""Convert a Markdown user guide to print-ready HTML, then PDF via Edge."""
from __future__ import annotations

import html
import re
import subprocess
import sys
from pathlib import Path

EDGE = Path(r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe")


def inline(text: str) -> str:
    parts: list[str] = []
    pos = 0
    pattern = re.compile(r"`([^`]+)`|\*\*([^*]+)\*\*")
    for match in pattern.finditer(text):
        parts.append(html.escape(text[pos : match.start()]))
        if match.group(1) is not None:
            parts.append(f"<code>{html.escape(match.group(1))}</code>")
        else:
            parts.append(f"<strong>{html.escape(match.group(2))}</strong>")
        pos = match.end()
    parts.append(html.escape(text[pos:]))
    return "".join(parts)


def render_table(rows: list[str]) -> str:
    body: list[str] = ["<table>"]
    header_done = False
    for raw in rows:
        cells = [c.strip() for c in raw.strip().strip("|").split("|")]
        if all(re.fullmatch(r":?-{3,}:?", c.replace(" ", "")) for c in cells):
            continue
        tag = "th" if not header_done else "td"
        if not header_done:
            body.append("<thead><tr>" + "".join(f"<{tag}>{inline(c)}</{tag}>" for c in cells) + "</tr></thead><tbody>")
            header_done = True
        else:
            body.append("<tr>" + "".join(f"<{tag}>{inline(c)}</{tag}>" for c in cells) + "</tr>")
    body.append("</tbody></table>")
    return "\n".join(body)


def md_to_html(md: str) -> str:
    lines = md.replace("\r\n", "\n").split("\n")
    out: list[str] = []
    i = 0
    while i < len(lines):
        line = lines[i]
        stripped = line.strip()

        if not stripped:
            i += 1
            continue

        if stripped == "---":
            out.append("<hr>")
            i += 1
            continue

        heading = re.match(r"^(#{1,3})\s+(.*)$", stripped)
        if heading:
            level = len(heading.group(1))
            out.append(f"<h{level}>{inline(heading.group(2))}</h{level}>")
            i += 1
            continue

        if stripped.startswith("|"):
            rows = []
            while i < len(lines) and lines[i].strip().startswith("|"):
                rows.append(lines[i])
                i += 1
            out.append(render_table(rows))
            continue

        if re.match(r"^\d+\.\s+", stripped):
            out.append("<ol>")
            while i < len(lines) and re.match(r"^\d+\.\s+", lines[i].strip()):
                item = re.sub(r"^\d+\.\s+", "", lines[i].strip())
                out.append(f"<li>{inline(item)}</li>")
                i += 1
            out.append("</ol>")
            continue

        if stripped.startswith("- "):
            out.append("<ul>")
            while i < len(lines) and lines[i].strip().startswith("- "):
                out.append(f"<li>{inline(lines[i].strip()[2:])}</li>")
                i += 1
            out.append("</ul>")
            continue

        para = [stripped]
        i += 1
        while i < len(lines):
            nxt = lines[i].strip()
            if (
                not nxt
                or nxt == "---"
                or nxt.startswith("|")
                or nxt.startswith("- ")
                or re.match(r"^\d+\.\s+", nxt)
                or re.match(r"^#{1,3}\s+", nxt)
            ):
                break
            para.append(nxt)
            i += 1
        out.append("<p>" + "<br>".join(inline(p) for p in para) + "</p>")

    return "\n".join(out)


CSS = """
@page { size: A4; margin: 16mm 14mm 18mm 14mm; }
html, body { margin: 0; padding: 0; }
body {
  font-family: "Segoe UI", "Calibri", Tahoma, Arial, sans-serif;
  color: #1a2332;
  font-size: 11pt;
  line-height: 1.55;
}
h1 { font-size: 20pt; margin: 0 0 10px; color: #0b3d2e; }
h2 { font-size: 14pt; margin: 22px 0 8px; color: #0b3d2e; page-break-after: avoid; }
h3 { font-size: 12pt; margin: 16px 0 6px; color: #1f4d3a; page-break-after: avoid; }
p { margin: 0 0 8px; }
hr { border: 0; border-top: 1px solid #c9d4cc; margin: 14px 0; }
ul, ol { margin: 0 0 10px; padding-left: 22px; }
body[dir="rtl"] ul, body[dir="rtl"] ol { padding-left: 0; padding-right: 22px; }
li { margin: 2px 0; }
code {
  font-family: Consolas, "Courier New", monospace;
  font-size: 9.5pt;
  background: #eef3ef;
  padding: 1px 4px;
  border-radius: 3px;
  direction: ltr;
  unicode-bidi: isolate;
}
table {
  width: 100%;
  border-collapse: collapse;
  margin: 8px 0 14px;
  font-size: 9.5pt;
  page-break-inside: avoid;
}
th, td {
  border: 1px solid #b7c4bb;
  padding: 6px 8px;
  vertical-align: top;
  text-align: left;
}
body[dir="rtl"] th, body[dir="rtl"] td { text-align: right; }
th { background: #0b3d2e; color: #fff; }
tr:nth-child(even) td { background: #f4f7f5; }
"""


def wrap(title: str, body: str, *, rtl: bool) -> str:
    lang = "ar" if rtl else "en"
    direction = "rtl" if rtl else "ltr"
    return f"""<!DOCTYPE html>
<html lang="{lang}">
<head>
<meta charset="utf-8">
<title>{html.escape(title)}</title>
<style>{CSS}</style>
</head>
<body dir="{direction}">
{body}
</body>
</html>
"""


def looks_arabic(text: str) -> bool:
    return bool(re.search(r"[\u0600-\u06FF]", text[:800]))


def main() -> int:
    src = Path(sys.argv[1]).resolve()
    rtl = "--rtl" in sys.argv[2:] or looks_arabic(src.read_text(encoding="utf-8"))
    out_arg = next((a for a in sys.argv[2:] if not a.startswith("--")), None)
    pdf_path = Path(out_arg).resolve() if out_arg else src.with_suffix(".pdf")
    html_path = pdf_path.with_suffix(".html")
    title = src.stem.replace("-", " ")
    html_path.write_text(
        wrap(title, md_to_html(src.read_text(encoding="utf-8")), rtl=rtl),
        encoding="utf-8",
    )

    if not EDGE.exists():
        print(f"Edge not found: {EDGE}", file=sys.stderr)
        return 1

    cmd = [
        str(EDGE),
        "--headless=new",
        "--disable-gpu",
        "--no-pdf-header-footer",
        f"--print-to-pdf={pdf_path}",
        html_path.as_uri(),
    ]
    completed = subprocess.run(cmd, check=False)
    if completed.returncode != 0 or not pdf_path.exists() or pdf_path.stat().st_size < 1000:
        print("PDF generation failed", file=sys.stderr)
        return completed.returncode or 1
    print(pdf_path)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
