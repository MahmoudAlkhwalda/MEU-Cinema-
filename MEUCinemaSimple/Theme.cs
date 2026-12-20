using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;

namespace MEUCinemaSimple
{
    // =====================================================================
    //  UI / UX ONLY - made with AI help (UI design is not part of the course).
    //
    //  This file only changes how the forms LOOK. It does not touch the
    //  database or the logic of any form. Every form calls it with one line:
    //      Theme.Apply(this);
    //
    //  How it knows what to do: in the Designer, some controls have a Tag
    //  that says their "role", for example:
    //      Tag = "primary"  -> main red button
    //      Tag = "card"     -> white box with rounded corners
    //      Tag = "title"    -> big page title
    //  Colors are taken from the Middle East University (MEU) website.
    // =====================================================================
    internal static class Theme
    {
        // ---------- MEU colors ----------
        static Color Maroon = Color.FromArgb(74, 12, 15);          // #4A0C0F  header / brand
        static Color Red = Color.FromArgb(138, 26, 26);            // #8A1A1A  main buttons
        static Color RedHover = Color.FromArgb(160, 32, 32);
        static Color RedPressed = Color.FromArgb(110, 20, 20);
        static Color RedTint = Color.FromArgb(248, 234, 234);      // selected rows, hovers
        static Color Peach = Color.FromArgb(240, 184, 160);        // #F0B8A0  accent text on maroon
        static Color Gold = Color.FromArgb(201, 150, 70);          // small gold details

        // ---------- neutral colors ----------
        static Color Page = Color.FromArgb(247, 244, 244);         // window background
        static Color Card = Color.White;
        static Color Line = Color.FromArgb(232, 224, 224);         // borders
        static Color InputLine = Color.FromArgb(214, 203, 203);
        static Color Ink = Color.FromArgb(33, 26, 26);             // main text
        static Color Ink2 = Color.FromArgb(105, 92, 92);           // secondary text
        static Color Ink3 = Color.FromArgb(150, 138, 138);         // hints
        static Color Green = Color.FromArgb(30, 128, 84);
        static Color GreenTint = Color.FromArgb(225, 243, 233);
        static Color DangerTint = Color.FromArgb(252, 232, 230);
        static Color Danger = Color.FromArgb(179, 38, 30);

        static string FontName = "Segoe UI";
        static string FontSemibold = "Segoe UI Semibold";

        // Button state for drawing: 0 = normal, 1 = mouse over, 2 = pressed
        static Dictionary<Control, int> buttonState = new Dictionary<Control, int>();

        public static void Apply(Form form)
        {
            form.BackColor = Page;
            form.ForeColor = Ink;
            UseBrandTitleBar(form);

            foreach (Control control in form.Controls.Cast<Control>().ToList())
            {
                Style(control, form);
            }
        }

        static string RoleOf(Control control)
        {
            return control.Tag as string ?? "";
        }

        // Styles one control, then the controls inside it.
        static void Style(Control control, Form form)
        {
            string role = RoleOf(control);

            if (control is Button button)
            {
                StyleButton(button, form, role);
            }
            else if (control is Label label)
            {
                StyleLabel(label, role);
            }
            else if (control is TextBox || control is NumericUpDown)
            {
                WrapInput(control);
                return;   // the input is now inside its own box
            }
            else if (control is ComboBox combo)
            {
                StyleCombo(combo);
            }
            else if (control is DateTimePicker picker)
            {
                picker.Font = new Font(FontName, 10.5F);
                picker.Top += Math.Max(0, (36 - picker.Height) / 2);
                picker.CalendarTitleBackColor = Red;
                picker.CalendarTitleForeColor = Color.White;
            }
            else if (control is CheckBox || control is RadioButton)
            {
                control.Font = new Font(FontName, 9.75F);
                control.ForeColor = Ink;
                control.Cursor = Cursors.Hand;
            }
            else if (control is DataGridView grid)
            {
                StyleGrid(grid);
            }
            else if (control is TabControl tabs)
            {
                StyleTabs(tabs);
            }
            else if (control is TabPage page)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = Page;
            }
            else if (control is Panel panel)
            {
                StylePanel(panel, role, form);
            }

            foreach (Control child in control.Controls.Cast<Control>().ToList())
            {
                Style(child, form);
            }
        }

        // ============================== Labels ==============================

        static void StyleLabel(Label label, string role)
        {
            label.UseMnemonic = false;
            if (role.StartsWith("brand-") || role.StartsWith("header-"))
            {
                label.BackColor = Color.Transparent;   // let the maroon glow show through
            }
            switch (role)
            {
                case "title-lg": label.Font = new Font(FontSemibold, 21F); label.ForeColor = Ink; break;
                case "title": label.Font = new Font(FontSemibold, 17F); label.ForeColor = Ink; break;
                case "card-title": label.Font = new Font(FontSemibold, 12.5F); label.ForeColor = Ink; break;
                case "subtitle": label.Font = new Font(FontName, 9.75F); label.ForeColor = Ink2; break;
                case "field": label.Font = new Font(FontSemibold, 9F); label.ForeColor = Ink2; break;
                case "hint": label.Font = new Font(FontName, 9F); label.ForeColor = Ink3; break;
                case "body": label.Font = new Font(FontName, 9.75F); label.ForeColor = Ink; break;
                case "caption": label.Font = new Font(FontSemibold, 8F); label.ForeColor = Ink3; break;
                case "stat": label.Font = new Font(FontSemibold, 15F); label.ForeColor = Red; break;
                case "divider": label.BackColor = Line; break;
                case "accent-line": label.BackColor = Gold; break;

                // on the maroon header / brand panels
                case "brand-title": label.Font = new Font(FontSemibold, 30F); label.ForeColor = Color.White; break;
                case "brand-title-sm": label.Font = new Font(FontSemibold, 17F); label.ForeColor = Color.White; break;
                case "brand-accent": label.Font = new Font(FontName, 12F); label.ForeColor = Peach; break;
                case "brand-muted": label.Font = new Font(FontName, 10F); label.ForeColor = Color.FromArgb(225, 196, 190); break;
                case "brand-caption": label.Font = new Font(FontSemibold, 8.5F); label.ForeColor = Peach; break;
                case "header-title": label.Font = new Font(FontSemibold, 15F); label.ForeColor = Color.White; break;
                case "header-title-sm": label.Font = new Font(FontSemibold, 13F); label.ForeColor = Color.White; break;
                case "header-muted": label.Font = new Font(FontName, 10F); label.ForeColor = Peach; break;
                case "header-text": label.Font = new Font(FontName, 10F); label.ForeColor = Color.White; break;
                case "header-caption": label.Font = new Font(FontSemibold, 8F); label.ForeColor = Peach; break;

                case "screen":
                    label.Paint += PaintScreen;
                    break;
                case "swatch":
                    label.Paint += (sender, e) =>
                    {
                        e.Graphics.Clear(label.Parent.BackColor);
                        PaintSeat(e.Graphics, label, new Rectangle(0, 0, label.Width, label.Height), false, 4);
                    };
                    break;
                default:
                    // Row letters on the seat map
                    if (label.Parent != null && label.Parent.Name == "panelSeats")
                    {
                        label.Font = new Font(FontSemibold, 9F);
                        label.ForeColor = Ink3;
                    }
                    break;
            }
        }

        // ============================== Panels ==============================

        static void StylePanel(Panel panel, string role, Form form)
        {
            SetDoubleBuffered(panel);

            if (role == "card" || role == "card-accent")
            {
                panel.BackColor = Card;
                panel.Paint += (sender, e) =>
                {
                    Graphics g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(panel.Parent.BackColor);
                    Rectangle box = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                    using (GraphicsPath path = Rounded(box, 10))
                    using (SolidBrush fill = new SolidBrush(Card))
                    using (Pen border = new Pen(Line))
                    {
                        g.FillPath(fill, path);
                        g.DrawPath(border, path);
                    }
                    if (role == "card-accent")
                    {
                        using (GraphicsPath stripe = Rounded(new Rectangle(0, 14, 4, panel.Height - 28), 2))
                        using (SolidBrush red = new SolidBrush(Red))
                        {
                            g.FillPath(red, stripe);
                        }
                    }
                };
            }
            else if (role == "header-panel" || role == "brand-panel")
            {
                panel.BackColor = Maroon;
                panel.Paint += (sender, e) => PaintBrandPanel(e.Graphics, panel, role == "brand-panel");
            }
            else if (panel.Name == "panelSeats")
            {
                // Seat buttons are created by code later; style each one when it is added
                // and keep the whole seat map centered.
                panel.ControlAdded += (sender, e) =>
                {
                    Style(e.Control, form);
                    CenterLater(panel);
                };
            }
        }

        // Maroon background with a soft warm glow (like the MEU website).
        static void PaintBrandPanel(Graphics g, Panel panel, bool bigGlow)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Maroon);

            int size = bigGlow ? panel.Width * 2 : panel.Height * 6;
            Rectangle glow = bigGlow
                ? new Rectangle(panel.Width - size / 2, panel.Height - size / 2, size, size)
                : new Rectangle(panel.Width - size / 2, -size / 2 + panel.Height / 2, size, size);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(glow);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(bigGlow ? 120 : 70, 190, 90, 40);
                    brush.SurroundColors = new[] { Color.FromArgb(0, Maroon) };
                    g.FillEllipse(brush, glow);
                }
            }
        }

        // ============================== Inputs ==============================

        // Puts a TextBox / NumericUpDown inside a white rounded box (taller, modern input).
        static void WrapInput(Control input)
        {
            Control parent = input.Parent;
            bool multiline = input is TextBox tb && tb.Multiline;

            Panel box = new Panel();
            box.Location = input.Location;
            box.Size = new Size(input.Width, multiline ? input.Height : 36);
            box.Anchor = input.Anchor;
            box.TabIndex = input.TabIndex;
            box.BackColor = parent.BackColor;
            box.Cursor = Cursors.IBeam;
            SetDoubleBuffered(box);

            parent.Controls.Add(box);
            box.Controls.Add(input);   // moves the input into the box

            input.Font = new Font(FontName, 10F);
            input.BackColor = Card;
            input.ForeColor = Ink;
            if (input is TextBox textBox)
            {
                textBox.BorderStyle = BorderStyle.None;
            }
            if (input is NumericUpDown number)
            {
                number.BorderStyle = BorderStyle.None;
            }

            if (multiline)
            {
                input.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                input.SetBounds(10, 8, box.Width - 20, box.Height - 16);
            }
            else
            {
                input.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                input.SetBounds(10, (box.Height - input.Height) / 2, box.Width - (input is NumericUpDown ? 14 : 20), input.Height);
                box.Resize += (sender, e) => input.Top = (box.ClientSize.Height - input.Height) / 2;
            }

            box.Click += (sender, e) => input.Focus();
            input.Enter += (sender, e) => box.Invalidate();
            input.Leave += (sender, e) => box.Invalidate();

            box.Paint += (sender, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(box.Parent.BackColor);
                bool focused = input.ContainsFocus;
                Rectangle area = new Rectangle(0, 0, box.Width - 1, box.Height - 1);
                using (GraphicsPath path = Rounded(area, 7))
                using (SolidBrush fill = new SolidBrush(Card))
                using (Pen border = new Pen(focused ? Red : InputLine, focused ? 1.6F : 1F))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(border, path);
                }
            };
        }

        // Drop-down lists use the modern Windows 11 look, centered in the same 36px row as the inputs.
        static void StyleCombo(ComboBox combo)
        {
            combo.FlatStyle = FlatStyle.Standard;
            combo.Font = new Font(FontName, 10.5F);
            combo.Cursor = Cursors.Hand;
            combo.Top += Math.Max(0, (36 - combo.Height) / 2);
        }

        // ============================== Buttons ==============================

        static void StyleButton(Button button, Form form, string role)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            SetDoubleBuffered(button);
            TrackMouse(button);

            // A seat (created by the code with a simple color like LightGreen)
            if (button.Parent != null && button.Parent.Name == "panelSeats")
            {
                button.Font = new Font(FontSemibold, 8.25F);
                button.Paint += (sender, e) =>
                {
                    e.Graphics.Clear(button.Parent.BackColor);
                    PaintSeat(e.Graphics, button, new Rectangle(0, 0, button.Width, button.Height), true, 7);
                };
                return;
            }

            if (role == "")
            {
                role = form.AcceptButton == button ? "primary" : "secondary";
            }
            button.Font = new Font(FontSemibold, 9.75F);
            button.Paint += (sender, e) => PaintButton(e.Graphics, button, role);
        }

        static void TrackMouse(Button button)
        {
            buttonState[button] = 0;
            button.MouseEnter += (s, e) => { buttonState[button] = 1; button.Invalidate(); };
            button.MouseLeave += (s, e) => { buttonState[button] = 0; button.Invalidate(); };
            button.MouseDown += (s, e) => { buttonState[button] = 2; button.Invalidate(); };
            button.MouseUp += (s, e) => { buttonState[button] = button.ClientRectangle.Contains(e.Location) ? 1 : 0; button.Invalidate(); };
            button.Disposed += (s, e) => buttonState.Remove(button);
        }

        static int StateOf(Control control)
        {
            return buttonState.ContainsKey(control) ? buttonState[control] : 0;
        }

        static void PaintButton(Graphics g, Button button, string role)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            ButtonRenderer.DrawParentBackground(g, button.ClientRectangle, button);
            int state = StateOf(button);

            Color fill, border, text;
            if (!button.Enabled)
            {
                fill = Color.FromArgb(240, 236, 236); border = fill; text = Ink3;
            }
            else if (role == "primary")
            {
                fill = state == 2 ? RedPressed : state == 1 ? RedHover : Red;
                border = fill; text = Color.White;
            }
            else if (role == "danger")
            {
                fill = state == 0 ? Card : DangerTint; border = Color.FromArgb(225, 160, 155); text = Danger;
            }
            else if (role == "header")
            {
                fill = state == 0 ? Color.FromArgb(0, 0, 0, 0) : Color.FromArgb(50, 255, 255, 255);
                border = Color.FromArgb(150, 255, 255, 255); text = Color.White;
            }
            else if (role == "link")
            {
                fill = button.Parent.BackColor; border = fill; text = state == 0 ? Red : RedHover;
            }
            else
            {
                fill = state == 2 ? Color.FromArgb(240, 233, 233) : state == 1 ? Color.FromArgb(249, 245, 245) : Card;
                border = InputLine; text = Ink;
            }

            Rectangle area = new Rectangle(0, 0, button.Width - 1, button.Height - 1);
            if (role != "link")
            {
                using (GraphicsPath path = Rounded(area, 8))
                using (SolidBrush brush = new SolidBrush(fill))
                using (Pen pen = new Pen(border))
                {
                    g.FillPath(brush, path);
                    g.DrawPath(pen, path);
                }
            }

            Font font = button.Font;
            if (role == "link" && state != 0)
            {
                font = new Font(button.Font, FontStyle.Underline);
            }
            TextFormatFlags align = role == "link" ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            TextRenderer.DrawText(g, button.Text, font, area, text,
                align | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        // The code gives seats simple colors (LightGreen, Gold, ...). Here we draw them nicely.
        static void PaintSeat(Graphics g, Control seat, Rectangle area, bool isButton, int radius)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color code = seat.BackColor;
            Color fill, border, text;

            if (code == Color.Gold) { fill = Color.FromArgb(251, 239, 212); border = Color.FromArgb(206, 160, 70); text = Color.FromArgb(120, 84, 14); }
            else if (code == Color.LightBlue) { fill = Color.FromArgb(226, 237, 249); border = Color.FromArgb(120, 160, 205); text = Color.FromArgb(40, 80, 125); }
            else if (code == Color.Gray) { fill = Color.FromArgb(234, 229, 229); border = fill; text = Color.FromArgb(185, 175, 175); }
            else if (code == Color.DodgerBlue) { fill = Red; border = RedPressed; text = Color.White; }
            else { fill = Card; border = Color.FromArgb(200, 186, 186); text = Ink; }

            bool hover = isButton && seat.Enabled && StateOf(seat) > 0;
            if (hover && code != Color.DodgerBlue)
            {
                border = Red;
            }

            Rectangle box = new Rectangle(area.X, area.Y, area.Width - 1, area.Height - 1);
            using (GraphicsPath path = Rounded(box, radius))
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border, hover ? 1.6F : 1F))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }

            if (isButton)
            {
                // small "seat back" line at the bottom
                using (Pen back = new Pen(Color.FromArgb(90, border), 2F))
                {
                    g.DrawLine(back, box.X + 9, box.Bottom - 4, box.Right - 9, box.Bottom - 4);
                }
                TextRenderer.DrawText(g, seat.Text, seat.Font, new Rectangle(box.X, box.Y, box.Width, box.Height - 3), text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        // The curved cinema screen above the seats.
        static void PaintScreen(object sender, PaintEventArgs e)
        {
            Label label = (Label)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(label.Parent.BackColor);

            int w = label.Width;
            Point start = new Point(30, 22), end = new Point(w - 30, 22);
            Point c1 = new Point(w / 3, 4), c2 = new Point(w * 2 / 3, 4);

            using (Pen glow = new Pen(Color.FromArgb(45, Gold), 12F))
            using (Pen line = new Pen(Gold, 4F))
            {
                glow.StartCap = LineCap.Round; glow.EndCap = LineCap.Round;
                line.StartCap = LineCap.Round; line.EndCap = LineCap.Round;
                g.DrawBezier(glow, start, c1, c2, end);
                g.DrawBezier(line, start, c1, c2, end);
            }
            using (Font font = new Font(FontSemibold, 7.5F))
            {
                TextRenderer.DrawText(g, "S C R E E N", font, new Rectangle(0, 24, w, 18), Ink3,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // Keeps the seat buttons in the middle of their panel.
        static HashSet<Panel> centerPending = new HashSet<Panel>();

        static void CenterLater(Panel panel)
        {
            if (!panel.IsHandleCreated || centerPending.Contains(panel))
            {
                return;
            }
            centerPending.Add(panel);
            panel.BeginInvoke(new Action(() =>
            {
                centerPending.Remove(panel);
                if (panel.Controls.Count == 0)
                {
                    return;
                }
                int left = panel.Controls.Cast<Control>().Min(c => c.Left);
                int right = panel.Controls.Cast<Control>().Max(c => c.Right);
                int top = panel.Controls.Cast<Control>().Min(c => c.Top);
                int bottom = panel.Controls.Cast<Control>().Max(c => c.Bottom);
                int shiftX = (panel.ClientSize.Width - (right - left)) / 2 - left;
                int shiftY = (panel.ClientSize.Height - (bottom - top)) / 4 - top;
                foreach (Control c in panel.Controls)
                {
                    if (shiftX > 0) c.Left += shiftX;
                    if (shiftY > 0) c.Top += shiftY;
                }
            }));
        }

        // ============================== Tables ==============================

        static void StyleGrid(DataGridView grid)
        {
            SetDoubleBuffered(grid);
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Card;
            grid.GridColor = Color.FromArgb(240, 234, 234);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowTemplate.Height = 38;
            grid.Font = new Font(FontName, 9.75F);

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Card;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink3;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Card;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Ink3;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(FontSemibold, 8F);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            grid.DefaultCellStyle.BackColor = Card;
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = RedTint;
            grid.DefaultCellStyle.SelectionForeColor = RedPressed;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.Paint += (sender, e) =>
            {
                // a line under the column titles
                using (Pen pen = new Pen(Line))
                {
                    e.Graphics.DrawLine(pen, 0, grid.ColumnHeadersHeight - 1, grid.Width, grid.ColumnHeadersHeight - 1);
                }
                // empty state: a friendly message when the table has no rows
                string tag = RoleOf(grid);
                if (grid.Rows.Count == 0 && tag.StartsWith("empty:"))
                {
                    Rectangle area = new Rectangle(0, grid.ColumnHeadersHeight, grid.Width, grid.Height - grid.ColumnHeadersHeight);
                    using (Font font = new Font(FontName, 10F))
                    {
                        TextRenderer.DrawText(e.Graphics, tag.Substring(6), font, area, Ink3,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }
            };

            // After data is loaded: nice column titles, number alignment, and better column widths.
            grid.DataBindingComplete += (sender, e) => FitColumns(grid);
            grid.Resize += (sender, e) => FitColumns(grid);

            // Status values are shown as colored "badges".
            grid.CellPainting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
                {
                    return;
                }
                string column = grid.Columns[e.ColumnIndex].Name;
                if (column != "Status" && column != "Payment Status")
                {
                    return;
                }

                string value = e.Value.ToString();
                bool good = value == "Confirmed" || value == "Paid";
                bool rowSelected = (e.State & DataGridViewElementStates.Selected) != 0;
                using (SolidBrush back = new SolidBrush(rowSelected ? RedTint : Card))
                using (Pen gridLine = new Pen(grid.GridColor))
                {
                    e.Graphics.FillRectangle(back, e.CellBounds);
                    e.Graphics.DrawLine(gridLine, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                }
                GraphicsState saved = e.Graphics.Save();   // keep the table's drawing settings
                e.Graphics.SetClip(e.CellBounds);

                using (Font font = new Font(FontSemibold, 8.25F))
                {
                    Size textSize = TextRenderer.MeasureText(value, font);
                    Rectangle pill = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2,
                                                   textSize.Width + 14, 22);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = Rounded(pill, 11))
                    using (SolidBrush brush = new SolidBrush(good ? GreenTint : DangerTint))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                    TextRenderer.DrawText(e.Graphics, value, font, pill, good ? Green : Danger,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                e.Graphics.Restore(saved);
                e.Handled = true;
            };
        }

        // If all columns fit, they share the full width. If not, the table keeps
        // each column readable and shows a horizontal scroll bar (no cut text).
        static void FitColumns(DataGridView grid)
        {
            if (grid.Columns.Count == 0)
            {
                return;
            }
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            int available = grid.ClientSize.Width - (grid.Rows.Count * grid.RowTemplate.Height + grid.ColumnHeadersHeight > grid.ClientSize.Height ? SystemInformation.VerticalScrollBarWidth : 0) - 2;

            // first try normal spacing; if the columns do not fit, try tighter spacing
            int total = MeasureColumns(grid, 6);
            if (total > available)
            {
                total = MeasureColumns(grid, 3);
            }

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible)
                {
                    continue;
                }
                int needed = (int)column.Tag;
                if (total <= available)
                {
                    column.MinimumWidth = needed;
                    column.FillWeight = needed;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                else
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    column.Width = needed;
                }
            }
            grid.Invalidate();
        }

        // Sets the cell spacing and returns the width all visible columns need.
        static int MeasureColumns(DataGridView grid, int padding)
        {
            grid.DefaultCellStyle.Padding = new Padding(padding, 0, padding, 0);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(padding, 0, padding, 0);
            int total = 0;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.HeaderText.Equals(column.HeaderText.ToUpper()))
                {
                    column.HeaderText = column.HeaderText.ToUpper();
                }
                column.MinimumWidth = 5;
                Type type = column.ValueType;
                if (type == typeof(decimal) || type == typeof(int) || type == typeof(double))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (type == typeof(bool))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (type == typeof(decimal) && string.IsNullOrEmpty(column.DefaultCellStyle.Format))
                {
                    column.DefaultCellStyle.Format = "0.00";
                }
                if (column.Visible)
                {
                    int needed = column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true);
                    if (column.Name == "Status" || column.Name == "Payment Status")
                    {
                        needed += 14;   // room for the badge
                    }
                    column.Tag = needed;
                    total += needed;
                }
            }

            return total;
        }

        // ============================== Tabs ==============================

        // Normal tab headers look old and cannot be restyled, so we hide them
        // and put a bar of buttons above the pages instead (each button opens one page).
        static void StyleTabs(TabControl tabs)
        {
            tabs.Appearance = TabAppearance.FlatButtons;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(0, 1);
            tabs.HandleCreated += (sender, e) => tabs.Region = PageArea(tabs);
            tabs.Resize += (sender, e) => tabs.Region = PageArea(tabs);

            FlowLayoutPanel bar = new FlowLayoutPanel();
            bar.Location = tabs.Location;
            bar.Size = new Size(tabs.Width, 44);
            bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bar.BackColor = Page;
            bar.Paint += (sender, e) =>
            {
                using (Pen pen = new Pen(Line))
                {
                    e.Graphics.DrawLine(pen, 0, bar.Height - 1, bar.Width, bar.Height - 1);
                }
            };
            tabs.Parent.Controls.Add(bar);
            tabs.Top += 56;
            tabs.Height -= 56;

            foreach (TabPage page in tabs.TabPages)
            {
                Button tabButton = new Button();
                tabButton.Text = page.Text;
                tabButton.UseMnemonic = false;
                tabButton.Font = new Font(FontSemibold, 10F);
                tabButton.Size = new Size(TextRenderer.MeasureText(page.Text, tabButton.Font).Width + 36, 44);
                tabButton.Margin = new Padding(0, 0, 4, 0);
                tabButton.FlatStyle = FlatStyle.Flat;
                tabButton.FlatAppearance.BorderSize = 0;
                tabButton.Cursor = Cursors.Hand;
                tabButton.Tag = page;
                TrackMouse(tabButton);
                tabButton.Click += (sender, e) => tabs.SelectedTab = page;
                tabButton.Paint += (sender, e) =>
                {
                    bool selected = tabs.SelectedTab == page;
                    e.Graphics.Clear(Page);
                    Color color = selected ? Red : StateOf(tabButton) > 0 ? Ink : Ink2;
                    TextRenderer.DrawText(e.Graphics, page.Text, tabButton.Font,
                        new Rectangle(0, 0, tabButton.Width, tabButton.Height - 3), color,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    if (selected)
                    {
                        using (SolidBrush line = new SolidBrush(Red))
                        {
                            e.Graphics.FillRectangle(line, 12, tabButton.Height - 3, tabButton.Width - 24, 3);
                        }
                    }
                };
                bar.Controls.Add(tabButton);
            }

            tabs.SelectedIndexChanged += (sender, e) =>
            {
                foreach (Control c in bar.Controls)
                {
                    c.Invalidate();
                }
            };
        }

        static Region PageArea(TabControl tabs)
        {
            Rectangle page = tabs.DisplayRectangle;
            page.Inflate(-2, -2);   // a little smaller, so no border line is left
            return new Region(page);
        }

        // ============================== Helpers ==============================

        static GraphicsPath Rounded(Rectangle r, int radius)
        {
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            GraphicsPath path = new GraphicsPath();
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Smoother drawing (no flicker) for our custom-painted controls.
        static void SetDoubleBuffered(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                           .SetValue(control, true);
        }

        // Windows 11: color the window title bar maroon, like the header.
        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        static void UseBrandTitleBar(Form form)
        {
            form.HandleCreated += (sender, e) =>
            {
                int dark = 1;
                int caption = Maroon.R | (Maroon.G << 8) | (Maroon.B << 16);   // Windows wants 0x00BBGGRR
                int text = 0xFFFFFF;
                DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int));     // light title bar buttons
                DwmSetWindowAttribute(form.Handle, 35, ref caption, sizeof(int));  // caption color
                DwmSetWindowAttribute(form.Handle, 36, ref text, sizeof(int));     // caption text color
            };
        }
    }
}
