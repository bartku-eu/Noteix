from PIL import Image, ImageDraw, ImageFont, ImageFilter
from pathlib import Path
import math

S = 2
OUT = Path('/workspace/Projects/Noteix/docs/mockups/about')
LOGO = Image.open('/workspace/Projects/Noteix/src/Noteix.Desktop/Assets/Noteix.png').convert('RGBA')
FONT_REG = '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'
FONT_BOLD = '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'

def font(size, bold=False):
    return ImageFont.truetype(FONT_BOLD if bold else FONT_REG, int(round(size * S)))

def text(draw, xy, value, size, color, bold=False, anchor='la', spacing=0.0):
    f = font(size, bold)
    x, y = xy[0] * S, xy[1] * S
    if not spacing:
        draw.text((x, y), value, font=f, fill=color, anchor=anchor)
        return
    # manual letter spacing
    widths = [f.getlength(ch) for ch in value]
    total = sum(widths) + spacing * S * max(0, len(value) - 1)
    if anchor[0] == 'm': x -= total / 2
    elif anchor[0] == 'r': x -= total
    for ch, w in zip(value, widths):
        draw.text((x, y), ch, font=f, fill=color, anchor='l' + anchor[1])
        x += w + spacing * S

def blend(c1, c2, t):
    return tuple(int(round(c1[i] * (1 - t) + c2[i] * t)) for i in range(3))

def rounded(draw, box, radius, fill=None, outline=None, width=1):
    x0, y0, x1, y1 = [v * S for v in box]
    draw.rounded_rectangle((x0, y0, x1, y1), radius=radius * S, fill=fill, outline=outline, width=max(1, int(round(width * S))))

def line(draw, pts, color, width=1.0):
    draw.line([(x * S, y * S) for x, y in pts], fill=color, width=max(1, int(round(width * S))))

def ellipse(draw, box, outline=None, fill=None, width=1.0):
    x0, y0, x1, y1 = [v * S for v in box]
    draw.ellipse((x0, y0, x1, y1), outline=outline, fill=fill, width=max(1, int(round(width * S))))

def icon_globe(d, x, y, size, color):
    w = max(1.2, size * 0.09)
    ellipse(d, (x, y, x + size, y + size), outline=color, width=w)
    line(d, [(x + 1.5, y + size / 2), (x + size - 1.5, y + size / 2)], color, w)
    ellipse(d, (x + size * 0.28, y, x + size * 0.72, y + size), outline=color, width=w * 0.9)
    line(d, [(x + size * 0.5, y), (x + size * 0.5, y + size)], color, w * 0.85)

def icon_github(d, x, y, size, color):
    # simplified octocat silhouette
    cx = x + size / 2
    ellipse(d, (cx - size * 0.34, y + size * 0.12, cx + size * 0.34, y + size * 0.78), fill=color)
    d.polygon([( (cx - size*0.34)*S, (y+size*0.30)*S), ((cx - size*0.42)*S, (y+size*0.02)*S), ((cx - size*0.12)*S, (y+size*0.16)*S) ], fill=color)
    d.polygon([( (cx + size*0.34)*S, (y+size*0.30)*S), ((cx + size*0.42)*S, (y+size*0.02)*S), ((cx + size*0.12)*S, (y+size*0.16)*S) ], fill=color)
    ellipse(d, (cx - size * 0.24, y + size * 0.78, cx + size * 0.24, y + size * 1.05), fill=color)

def icon_facebook(d, x, y, size, color, bg):
    ellipse(d, (x, y, x + size, y + size), fill=color)
    text(d, (x + size * 0.52, y + size * 0.50), 'f', size * 0.78, bg, bold=True, anchor='mm')

def icon_x(d, x, y, size, color):
    w = max(1.6, size * 0.14)
    line(d, [(x + size * 0.16, y + size * 0.12), (x + size * 0.84, y + size * 0.88)], color, w)
    line(d, [(x + size * 0.84, y + size * 0.12), (x + size * 0.16, y + size * 0.88)], color, w)

def icon_ext(d, x, y, size, color):
    w = max(1.1, size * 0.13)
    line(d, [(x + size * 0.15, y + size * 0.85), (x + size * 0.85, y + size * 0.15)], color, w)
    line(d, [(x + size * 0.38, y + size * 0.15), (x + size * 0.85, y + size * 0.15), (x + size * 0.85, y + size * 0.62)], color, w)

def icon_close(d, x, y, size, color):
    w = max(1.2, size * 0.13)
    line(d, [(x, y), (x + size, y + size)], color, w)
    line(d, [(x + size, y), (x, y + size)], color, w)

def make_theme(dark):
    if dark:
        return dict(
            ink='#E5ECFF', muted='#99ACCB', icon='#ABB2BE', tab='#202F46', strip='#1B293E',
            card='#223149', hair='#34465F', frame='#46586F', accent='#74AAFF', soft='#2C4160',
            home1='#1E2C42', home2='#19263B', desc='#C6D4EC', link_bg='#202F46', link_fg='#D7E0EE',
            soon='#8FA1BE', soon_border='#3B506C', close_bg='#2C4160', close_fg='#E5ECFF', close_border='#46586F'
        )
    return dict(
        ink='#101D4D', muted='#7386A8', icon='#737B87', tab='#F9FBFF', strip='#EFF3FD',
        card='#FFFFFF', hair='#E0E9F6', frame='#B9C3D2', accent='#1765FF', soft='#D6E7FD',
        home1='#FCFDFF', home2='#F3F8FF', desc='#3F5378', link_bg='#F9FBFF', link_fg='#26365B',
        soon='#9AA8BD', soon_border='#DCE5F2', close_bg='#EEF3FB', close_fg='#101D4D', close_border='#D5DFEE'
    )

def vertical_gradient(w, h, c1, c2):
    img = Image.new('RGB', (w, h), c1)
    d = ImageDraw.Draw(img)
    for yy in range(h):
        t = yy / max(1, h - 1)
        d.line([(0, yy), (w, yy)], fill=blend(c1, c2, t))
    return img

def draw_link_row(layer, draw, x, y, w, h, label, kind, active, theme):
    if active:
        rounded(draw, (x, y, x + w, y + h), 7, fill=theme['link_bg'], outline=theme['hair'], width=1)
    else:
        rounded(draw, (x, y, x + w, y + h), 7, fill=None, outline=theme['soon_border'], width=1)
    ic_x = x + 9; ic_y = y + (h - 14) / 2; sz = 14
    color = theme['accent'] if active else theme['icon']
    if kind == 'web': icon_globe(draw, ic_x, ic_y, sz, color)
    elif kind == 'github': icon_github(draw, ic_x, ic_y, sz, color)
    elif kind == 'fb': icon_facebook(draw, ic_x, ic_y, sz, color, theme['card'])
    elif kind == 'x': icon_x(draw, ic_x, ic_y, sz, color)
    text(draw, (x + 31, y + h / 2), label, 12.5, theme['link_fg'] if active else theme['soon'], bold=False, anchor='lm')
    if active:
        icon_ext(draw, x + w - 21, y + (h - 11) / 2, 11, theme['muted'])
    else:
        text(draw, (x + w - 9, y + h / 2), 'wkrótce', 10, theme['soon'], anchor='rm')

def render_wide(dark):
    th = make_theme(dark)
    W, H = 760, 512
    pad = 40
    CW, CH = W + pad * 2, H + pad * 2
    canvas = Image.new('RGBA', (CW * S, CH * S), (221, 227, 236, 255))
    # shadow
    sh = Image.new('RGBA', canvas.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(sh)
    sd.rounded_rectangle(((pad) * S, (pad + 10) * S, (pad + W) * S, (pad + H + 10) * S), radius=12 * S, fill=(15, 25, 40, 105))
    sh = sh.filter(ImageFilter.GaussianBlur(15 * S))
    canvas.alpha_composite(sh)
    # window layer
    win = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0))
    wd = ImageDraw.Draw(win)
    # body gradient
    grad = vertical_gradient(W * S, H * S, tuple(int(th['home1'][i:i+2], 16) for i in (1,3,5)), tuple(int(th['home2'][i:i+2], 16) for i in (1,3,5)))
    win.paste(grad, (0, 0))
    # titlebar
    wd.rectangle((0, 0, W * S, 34 * S), fill=th['tab'])
    wd.rectangle((0, 33 * S, W * S, 34 * S), fill=th['hair'])
    logo_small = LOGO.resize((16 * S, 16 * S), Image.LANCZOS)
    win.alpha_composite(logo_small, (12 * S, 9 * S))
    text(wd, (36, 17), 'O aplikacji', 11, th['ink'], bold=True, anchor='lm')
    icon_close(wd, W - 25, 12, 10, th['muted'])
    # card
    cx, cy, cw, ch = 24, 56, 712, 380
    rounded(wd, (cx, cy, cx + cw, cy + ch), 10, fill=th['card'], outline=th['hair'], width=1)
    # separator
    sep_x = cx + 431
    line(wd, [(sep_x, cy + 1), (sep_x, cy + ch - 1)], th['hair'], 1)
    # left pane
    lx = cx + 24
    # logo + name
    logo = LOGO.resize((56 * S, 56 * S), Image.LANCZOS)
    win.alpha_composite(logo, (lx * S, (cy + 22) * S))
    text(wd, (lx + 70, cy + 22 + 28), 'Noteix', 24, th['ink'], bold=True, anchor='lm')
    text(wd, (lx, cy + 98), 'Prosty, nowoczesny edytor tekstu z kartami,', 13, th['desc'])
    text(wd, (lx, cy + 118), 'dwoma panelami i obsługą folderów projektów.', 13, th['desc'])
    # metadata pinned bottom
    meta_line_y = cy + ch - 68
    line(wd, [(lx, meta_line_y), (sep_x - 24, meta_line_y)], th['hair'], 1)
    text(wd, (lx, meta_line_y + 14), 'WERSJA', 10, th['muted'], bold=True, spacing=1.1)
    text(wd, (lx, meta_line_y + 32), 'RC', 15, th['ink'], bold=True)
    mx = lx + 130
    text(wd, (mx, meta_line_y + 14), 'BUILD', 10, th['muted'], bold=True, spacing=1.1)
    text(wd, (mx, meta_line_y + 32), '261230008', 15, th['ink'], bold=True)
    # right pane
    rx = sep_x + 24
    rw = cx + cw - rx - 24
    text(wd, (rx, cy + 22), 'TWÓRCA', 10, th['muted'], bold=True, spacing=1.2)
    text(wd, (rx, cy + 42), 'BARTKU.EU', 19, th['ink'], bold=True, spacing=0.4)
    ly = cy + 88
    for i, (label, kind, active) in enumerate([
        ('Strona internetowa', 'web', True),
        ('GitHub', 'github', True),
        ('Facebook', 'fb', False),
        ('X', 'x', False),
    ]):
        draw_link_row(win, wd, rx, ly + i * 38, rw, 32, label, kind, active, th)
    cp_line = cy + ch - 60
    line(wd, [(rx, cp_line), (cx + cw - 24, cp_line)], th['hair'], 1)
    text(wd, (rx, cp_line + 16), '© 2026 BARTKU.EU', 11.5, th['muted'])
    # close button
    bw, bh = 100, 34
    bx = (W - bw) / 2; by = cy + ch + 16
    rounded(wd, (bx, by, bx + bw, by + bh), 7, fill=th['close_bg'], outline=th['close_border'], width=1)
    text(wd, (bx + bw / 2, by + bh / 2), 'Zamknij', 12, th['close_fg'], anchor='mm')
    # clip to rounded window
    mask = Image.new('L', (W * S, H * S), 0)
    md = ImageDraw.Draw(mask)
    md.rounded_rectangle((0, 0, W * S, H * S), radius=10 * S, fill=255)
    win.putalpha(mask)
    # window border
    bd = ImageDraw.Draw(win)
    # draw after alpha? draw border on overlay
    overlay = Image.new('RGBA', win.size, (0,0,0,0))
    od = ImageDraw.Draw(overlay)
    od.rounded_rectangle((0, 0, W * S - 1, H * S - 1), radius=10 * S, outline=th['frame'], width=S)
    win.alpha_composite(overlay)
    canvas.alpha_composite(win, (pad * S, pad * S))
    out = canvas.convert('RGB').resize((CW, CH), Image.LANCZOS)
    name = 'noteix-about-dark.png' if dark else 'noteix-about-light.png'
    out.save(OUT / name)
    print('saved', OUT / name, out.size)

def render_narrow(dark=True):
    th = make_theme(dark)
    W, H = 440, 628
    pad = 40
    CW, CH = W + pad * 2, H + pad * 2
    canvas = Image.new('RGBA', (CW * S, CH * S), (221, 227, 236, 255))
    sh = Image.new('RGBA', canvas.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(sh)
    sd.rounded_rectangle(((pad) * S, (pad + 10) * S, (pad + W) * S, (pad + H + 10) * S), radius=12 * S, fill=(15, 25, 40, 105))
    canvas.alpha_composite(sh.filter(ImageFilter.GaussianBlur(15 * S)))
    win = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); wd = ImageDraw.Draw(win)
    c1 = tuple(int(th['home1'][i:i+2], 16) for i in (1,3,5)); c2 = tuple(int(th['home2'][i:i+2], 16) for i in (1,3,5))
    win.paste(vertical_gradient(W * S, H * S, c1, c2), (0, 0))
    wd.rectangle((0, 0, W * S, 34 * S), fill=th['tab']); wd.rectangle((0, 33 * S, W * S, 34 * S), fill=th['hair'])
    win.alpha_composite(LOGO.resize((16 * S, 16 * S), Image.LANCZOS), (12 * S, 9 * S))
    text(wd, (36, 17), 'O aplikacji', 11, th['ink'], bold=True, anchor='lm')
    icon_close(wd, W - 25, 12, 10, th['muted'])
    cx, cy, cw = 16, 54, 408
    # card height computed
    card_bottom = 552
    ch = card_bottom - cy
    rounded(wd, (cx, cy, cx + cw, card_bottom), 10, fill=th['card'], outline=th['hair'], width=1)
    px = cx + 16; rw = cw - 32
    # app head compact
    win.alpha_composite(LOGO.resize((48 * S, 48 * S), Image.LANCZOS), (px * S, (cy + 16) * S))
    text(wd, (px + 60, cy + 16 + 24), 'Noteix', 22, th['ink'], bold=True, anchor='lm')
    text(wd, (px, cy + 80), 'Prosty, nowoczesny edytor tekstu z kartami,', 12.5, th['desc'])
    text(wd, (px, cy + 99), 'dwoma panelami i obsługą folderów.', 12.5, th['desc'])
    meta_line_y = cy + 136
    line(wd, [(px, meta_line_y), (px + rw, meta_line_y)], th['hair'], 1)
    text(wd, (px, meta_line_y + 12), 'WERSJA', 9.5, th['muted'], bold=True, spacing=1.1)
    text(wd, (px, meta_line_y + 28), 'RC', 14, th['ink'], bold=True)
    mx = px + 118
    text(wd, (mx, meta_line_y + 12), 'BUILD', 9.5, th['muted'], bold=True, spacing=1.1)
    text(wd, (mx, meta_line_y + 28), '261230008', 14, th['ink'], bold=True)
    sep_y = cy + 214
    line(wd, [(cx + 1, sep_y), (cx + cw - 1, sep_y)], th['hair'], 1)
    # creator pane
    ry = sep_y + 16
    text(wd, (px, ry), 'TWÓRCA', 10, th['muted'], bold=True, spacing=1.2)
    text(wd, (px, ry + 18), 'BARTKU.EU', 18, th['ink'], bold=True, spacing=0.4)
    ly = ry + 58
    for i, (label, kind, active) in enumerate([
        ('Strona internetowa', 'web', True),
        ('GitHub', 'github', True),
        ('Facebook', 'fb', False),
        ('X', 'x', False),
    ]):
        draw_link_row(win, wd, px, ly + i * 38, rw, 32, label, kind, active, th)
    cp_line = card_bottom - 48
    line(wd, [(px, cp_line), (px + rw, cp_line)], th['hair'], 1)
    text(wd, (px, cp_line + 16), '© 2026 BARTKU.EU', 11.5, th['muted'])
    # close
    bw, bh = 100, 34; bx = (W - bw) / 2; by = card_bottom + 18
    rounded(wd, (bx, by, bx + bw, by + bh), 7, fill=th['close_bg'], outline=th['close_border'], width=1)
    text(wd, (bx + bw / 2, by + bh / 2), 'Zamknij', 12, th['close_fg'], anchor='mm')
    mask = Image.new('L', (W * S, H * S), 0); md = ImageDraw.Draw(mask)
    md.rounded_rectangle((0, 0, W * S, H * S), radius=10 * S, fill=255)
    win.putalpha(mask)
    overlay = Image.new('RGBA', win.size, (0, 0, 0, 0)); od = ImageDraw.Draw(overlay)
    od.rounded_rectangle((0, 0, W * S - 1, H * S - 1), radius=10 * S, outline=th['frame'], width=S)
    win.alpha_composite(overlay)
    canvas.alpha_composite(win, (pad * S, pad * S))
    out = canvas.convert('RGB').resize((CW, CH), Image.LANCZOS)
    path = OUT / 'noteix-about-narrow-dark.png'
    out.save(path)
    print('saved', path, out.size)

render_wide(True)
render_wide(False)
render_narrow(True)
