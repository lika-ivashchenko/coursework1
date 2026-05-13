#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArraySearch
{
    public class MainForm : Form
    {
        private static readonly Color CBg         = Color.FromArgb(245, 240, 255);
        private static readonly Color CPanel      = Color.FromArgb(255, 255, 255);
        private static readonly Color CAccent     = Color.FromArgb(120, 80, 180);
        private static readonly Color CAccentDark = Color.FromArgb(85, 50, 140);
        private static readonly Color CBtnGen     = Color.FromArgb(120, 80, 180);
        private static readonly Color CBtnSearch  = Color.FromArgb(90, 155, 100);
        private static readonly Color CBtnArray   = Color.FromArgb(160, 110, 210);
        private static readonly Color CHdrBg      = Color.FromArgb(110, 70, 170);
        private static readonly Color CRowAlt     = Color.FromArgb(248, 244, 255);
        private static readonly Color CFound      = Color.FromArgb(210, 245, 215);
        private static readonly Color CBest       = Color.FromArgb(170, 235, 180);
        private static readonly Color CStatusBg   = Color.FromArgb(85, 50, 140);
        
        private const int FormHeightNormal   = 610;
        private const int FormHeightExpanded = 910;

        //стан сортування 
        private bool _sortAscending = true;
        private List<SearchResult> _lastResults;
        
        private readonly ArrayGenerator _generator = new ArrayGenerator();
        private readonly SearchEngine   _engine    = new SearchEngine();
        private int[] _array;
        
        private Label        _lblTitle;
        private GroupBox     _grpGenerate;
        private Label        _lblSizeHint;
        private Label        _lblSizeLabel;
        private TextBox      _txtSize;
        private Button       _btnGenerate;
        private GroupBox     _grpSearch;
        private Label        _lblSearchLabel;
        private TextBox      _txtSearch;
        private Button       _btnSearch;
        private DataGridView _dgvResults;
        private Button       _btnToggleSort;
        private Button       _btnShowArray;
        private Panel        _pnlArrayView;
        private ListBox      _lstArray;
        private Label        _lblArrayInfo;
        private StatusStrip  _statusStrip;
        private ToolStripStatusLabel _lblStatus;

        public MainForm()
        {
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text            = "Пошук елементів в масиві";
            this.Size            = new Size(800, FormHeightNormal);
            this.MinimumSize     = new Size(800, FormHeightNormal);
            this.MaximumSize     = new Size(800, FormHeightExpanded);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = CBg;

            // заголовок 
            _lblTitle = new Label
            {
                Text      = ":: Пошук елементів в масиві ::",
                Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = CAccentDark,
                AutoSize  = false,
                Size      = new Size(760, 44),
                Location  = new Point(10, 8),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // «генерація» 
            _grpGenerate = new GroupBox
            {
                Text      = "  Генерація масиву",
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = CAccent,
                Location  = new Point(10, 58),
                Size      = new Size(760, 105),
                BackColor = CPanel
            };

            _lblSizeHint = new Label
            {
                Text      = "ℹ  Допустимий діапазон: від 100 до 50 000 елементів",
                AutoSize  = true,
                Location  = new Point(14, 24),
                ForeColor = Color.FromArgb(130, 90, 180),
                Font      = new Font("Segoe UI", 8.8f, FontStyle.Italic)
            };

            _lblSizeLabel = new Label
            {
                Text      = "Кількість елементів:",
                AutoSize  = true,
                Location  = new Point(14, 62),
                ForeColor = Color.FromArgb(50, 30, 80)
            };

            _txtSize = new TextBox
            {
                Location        = new Point(182, 59),
                Size            = new Size(130, 26),
                MaxLength       = 5,
                PlaceholderText = "напр. 1000",
                BackColor       = Color.FromArgb(250, 247, 255),
                BorderStyle     = BorderStyle.FixedSingle
            };
            _txtSize.KeyPress += TxtSize_KeyPress;

            _btnGenerate = new Button
            {
                Text      = "⟳  Згенерувати масив",
                Location  = new Point(330, 55),
                Size      = new Size(210, 34),
                BackColor = CBtnGen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            _btnGenerate.FlatAppearance.BorderSize = 0;
            _btnGenerate.Click += BtnGenerate_Click;

            _grpGenerate.Controls.AddRange(new Control[]
                { _lblSizeHint, _lblSizeLabel, _txtSize, _btnGenerate });

            // «пошук» 
            _grpSearch = new GroupBox
            {
                Text      = "  Пошук елемента",
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = CAccent,
                Location  = new Point(10, 172),
                Size      = new Size(760, 80),
                BackColor = CPanel
            };

            _lblSearchLabel = new Label
            {
                Text      = "Значення для пошуку:",
                AutoSize  = true,
                Location  = new Point(14, 34),
                ForeColor = Color.FromArgb(50, 30, 80)
            };

            _txtSearch = new TextBox
            {
                Location        = new Point(190, 31),
                Size            = new Size(130, 26),
                MaxLength       = 9,
                PlaceholderText = "число",
                BackColor       = Color.FromArgb(250, 247, 255),
                BorderStyle     = BorderStyle.FixedSingle
            };
            _txtSearch.KeyPress += TxtSearch_KeyPress;

            _btnSearch = new Button
            {
                Text      = "🔍  Знайти",
                Location  = new Point(340, 28),
                Size      = new Size(160, 34),
                BackColor = CBtnSearch,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Enabled   = false,
                Cursor    = Cursors.Hand
            };
            _btnSearch.FlatAppearance.BorderSize = 0;
            _btnSearch.Click += BtnSearch_Click;

            _grpSearch.Controls.AddRange(new Control[]
                { _lblSearchLabel, _txtSearch, _btnSearch });

            // кнопки над табличкою більше-менше
            _btnToggleSort = new Button
            {
                Text      = "↑  За часом: менше → більше",
                Location  = new Point(10, 261),
                Size      = new Size(230, 28),
                BackColor = Color.FromArgb(180, 150, 220),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 8.8f),
                Cursor    = Cursors.Hand,
                Enabled   = false
            };
            _btnToggleSort.FlatAppearance.BorderSize = 0;
            _btnToggleSort.Click += BtnToggleSort_Click;

            _btnShowArray = new Button
            {
                Text      = "▼  Показати весь масив",
                Location  = new Point(560, 261),
                Size      = new Size(210, 28),
                BackColor = CBtnArray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 8.8f),
                Cursor    = Cursors.Hand,
                Enabled   = false
            };
            _btnShowArray.FlatAppearance.BorderSize = 0;
            _btnShowArray.Click += BtnShowArray_Click;

            // DataGridView 
            _dgvResults = new DataGridView
            {
                Location              = new Point(10, 295),
                Size                  = new Size(760, 230),
                ReadOnly              = true,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible     = false,
                BackgroundColor       = CPanel,
                BorderStyle           = BorderStyle.None,
                CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor             = Color.FromArgb(215, 205, 235),
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode         = DataGridViewSelectionMode.CellSelect,
                MultiSelect           = false,
                Font                  = new Font("Segoe UI", 9.5f),
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            _dgvResults.ColumnHeadersHeight = 30;
            _dgvResults.RowTemplate.Height  = 30;

            _dgvResults.ColumnHeadersDefaultCellStyle.BackColor = CHdrBg;
            _dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvResults.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _dgvResults.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _dgvResults.EnableHeadersVisualStyles               = false;
            _dgvResults.SelectionChanged += (s, ea) => _dgvResults.ClearSelection();

            _dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Method", HeaderText = "Метод пошуку", FillWeight = 36,
                DefaultCellStyle = {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding   = new Padding(8, 0, 0, 0)
                }
            });
            _dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Result", HeaderText = "Результат", FillWeight = 28,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            _dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Time", HeaderText = "Час (мс)", FillWeight = 20,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            _dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Index", HeaderText = "Індекс", FillWeight = 16,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // розкладна панель масиву
            _pnlArrayView = new Panel
            {
                Location    = new Point(10, 535),
                Size        = new Size(760, 310),
                BackColor   = CPanel,
                BorderStyle = BorderStyle.None,
                Visible     = false
            };

            _lblArrayInfo = new Label
            {
                Text      = string.Empty,
                AutoSize  = false,
                Size      = new Size(740, 22),
                Location  = new Point(6, 4),
                ForeColor = CAccentDark,
                Font      = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };

            _lstArray = new ListBox
            {
                Location            = new Point(6, 28),
                Size                = new Size(748, 272),
                BackColor           = Color.FromArgb(251, 248, 255),
                ForeColor           = Color.FromArgb(40, 20, 70),
                Font                = new Font("Consolas", 9.5f),
                BorderStyle         = BorderStyle.FixedSingle,
                ScrollAlwaysVisible = true,
                HorizontalScrollbar = false
            };

            _pnlArrayView.Controls.Add(_lblArrayInfo);
            _pnlArrayView.Controls.Add(_lstArray);

            // StatusStrip 
            _statusStrip = new StatusStrip
            {
                BackColor  = CStatusBg,
                SizingGrip = false
            };
            _lblStatus = new ToolStripStatusLabel
            {
                Text      = "Готово. Згенеруйте масив для початку роботи.",
                ForeColor = Color.FromArgb(230, 218, 255),
                Font      = new Font("Segoe UI", 9f)
            };
            _statusStrip.Items.Add(_lblStatus);

            this.Controls.AddRange(new Control[]
            {
                _lblTitle, _grpGenerate, _grpSearch,
                _btnToggleSort, _btnShowArray,
                _dgvResults, _pnlArrayView, _statusStrip
            });

            this.ResumeLayout();
        }
        
        // фільтри клавіатури
        private void TxtSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void TxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '-'
                && ((TextBox)sender).SelectionStart == 0
                && !((TextBox)sender).Text.Contains("-"))
                return;
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }
        
        // генерація масиву
        private async void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtSize.Text))
            {
                ShowError("Поле кількості елементів порожнє.\nВведіть ціле число від 100 до 50 000.");
                return;
            }
            if (!int.TryParse(_txtSize.Text, out int size))
            {
                ShowError("Некоректне значення. Введіть ціле число від 100 до 50 000.");
                return;
            }
            if (size < 100 || size > 50_000)
            {
                ShowError($"Введено: {size}.\nДіапазон: від 100 до 50 000 елементів.");
                return;
            }

            _btnGenerate.Enabled  = false;
            _btnSearch.Enabled    = false;
            _btnShowArray.Enabled = false;
            SetStatus("⏳  Генерація масиву…", Color.FromArgb(255, 215, 100));

            if (_pnlArrayView.Visible) CollapseArrayPanel();

            try
            {
                int[] newArr = await Task.Run(() => _generator.Generate(size));
                _array = newArr;

                _dgvResults.Rows.Clear();
                _lastResults          = null;
                _btnSearch.Enabled    = true;
                _btnShowArray.Enabled = true;
                _btnToggleSort.Enabled = false;
                SetStatus($"✅  Масив згенеровано та відсортовано  ({size} елем.)",
                          Color.FromArgb(160, 240, 170));
            }
            catch (Exception ex)
            {
                ShowError("Помилка генерації: " + ex.Message);
                SetStatus("❌  Помилка генерації.", Color.FromArgb(255, 150, 150));
            }
            finally
            {
                _btnGenerate.Enabled = true;
            }
        }
        
        // пошук
        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            if (_array == null) { ShowError("Спочатку згенеруйте масив."); return; }
            if (string.IsNullOrWhiteSpace(_txtSearch.Text))
            {
                ShowError("Поле пошуку порожнє.\nВведіть ціле число для пошуку.");
                return;
            }
            if (!int.TryParse(_txtSearch.Text, out int target))
            {
                ShowError("Некоректне значення. Введіть ціле число.");
                return;
            }

            _btnSearch.Enabled     = false;
            _btnGenerate.Enabled   = false;
            _btnToggleSort.Enabled = false;
            _dgvResults.Rows.Clear();
            SetStatus("⏳  Пошук виконується…", Color.FromArgb(255, 215, 100));

            int[] snapshot = _array;

            try
            {
                List<SearchResult> results =
                    await Task.Run(() => _engine.SearchAll(snapshot, target));

                _sortAscending = true;
                _lastResults   = results;
                ApplySortAndFill();

                bool anyFound = results.Any(r => r.Found);
                if (anyFound)
                {
                    var fastest = results.Where(r => r.Found).OrderBy(r => r.ElapsedMs).First();
                    SetStatus(
                        $"✅  Елемент {target} знайдено (індекс {fastest.Index})  " +
                        $"| Найшвидший: {fastest.MethodName} — {fastest.ElapsedMs:F4} мс",
                        Color.FromArgb(160, 240, 170));
                }
                else
                {
                    SetStatus($"⚠️  Елемент {target} не знайдений у масиві.",
                              Color.FromArgb(255, 190, 190));
                }

                _btnToggleSort.Enabled = true;
                UpdateSortButton();
            }
            catch (Exception ex)
            {
                ShowError("Помилка пошуку: " + ex.Message);
                SetStatus("❌  Помилка пошуку.", Color.FromArgb(255, 150, 150));
            }
            finally
            {
                _btnGenerate.Enabled = true;
                _btnSearch.Enabled   = _array != null;
            }
        }
        
        // сортування
        private void BtnToggleSort_Click(object sender, EventArgs e)
        {
            if (_lastResults == null) return;
            _sortAscending = !_sortAscending;
            ApplySortAndFill();
            UpdateSortButton();
        }

        private void UpdateSortButton()
        {
            _btnToggleSort.Text = _sortAscending
                ? "↑  За часом: менше → більше"
                : "↓  За часом: більше → менше";
        }

        private void ApplySortAndFill()
        {
            if (_lastResults == null) return;
            var sorted = _sortAscending
                ? _lastResults.OrderBy(r => r.ElapsedMs).ToList()
                : _lastResults.OrderByDescending(r => r.ElapsedMs).ToList();
            FillGrid(sorted);
        }
        
        // заповнення таблиці
        private void FillGrid(List<SearchResult> sorted)
        {
            _dgvResults.SuspendLayout();
            _dgvResults.Rows.Clear();

            double bestMs = sorted.Where(r => r.Found)
                                  .Select(r => r.ElapsedMs)
                                  .DefaultIfEmpty(double.MaxValue)
                                  .Min();

            int rowIdx = 0;
            foreach (var r in sorted)
            {
                _dgvResults.Rows.Add(
                    r.MethodName,
                    r.Found ? "Знайдено  ✔" : "Не знайдено  ✘",
                    r.ElapsedMs.ToString("F4"),
                    r.Found ? r.Index.ToString() : "—"
                );

                var row    = _dgvResults.Rows[rowIdx];
                bool isBest = r.Found && Math.Abs(r.ElapsedMs - bestMs) < 1e-9;

                Color bg, fg;
                if (isBest)       { bg = CBest;  fg = Color.FromArgb(0, 90, 20); }
                else if (r.Found) { bg = CFound; fg = Color.FromArgb(0, 100, 30); }
                else              { bg = rowIdx % 2 == 0 ? Color.White : CRowAlt;
                                    fg = Color.FromArgb(160, 30, 30); }

                Font cellFont = isBest
                    ? new Font("Segoe UI", 9.5f, FontStyle.Bold)
                    : new Font("Segoe UI", 9.5f);

                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor          = bg;
                    cell.Style.ForeColor          = fg;
                    cell.Style.SelectionBackColor = bg;
                    cell.Style.SelectionForeColor = fg;
                    cell.Style.Font               = cellFont;
                }
                rowIdx++;
            }

            _dgvResults.ClearSelection();
            _dgvResults.ResumeLayout();
        }
        
        // Розкладна панель масиву
        private void BtnShowArray_Click(object sender, EventArgs e)
        {
            if (_pnlArrayView.Visible) CollapseArrayPanel();
            else                       ExpandArrayPanel();
        }

        private void ExpandArrayPanel()
        {
            if (_array == null) return;

            _lstArray.BeginUpdate();
            _lstArray.Items.Clear();

            const int perRow = 10;
            for (int i = 0; i < _array.Length; i += perRow)
            {
                int count = Math.Min(perRow, _array.Length - i);
                var nums  = new int[count];
                Array.Copy(_array, i, nums, 0, count);
                string line = $"[{i,5}–{i + count - 1,-5}]  " +
                              string.Join("  ", nums.Select(n => n.ToString().PadLeft(7)));
                _lstArray.Items.Add(line);
            }
            _lstArray.EndUpdate();

            _lblArrayInfo.Text = $"Масив: {_array.Length} елем. | " +
                                 $"мін: {_array[0]}  макс: {_array[_array.Length - 1]}  " +
                                 "(відсортовано за зростанням)";

            _pnlArrayView.Visible  = true;
            _btnShowArray.Text     = "▲  Сховати масив";
            this.Height            = FormHeightExpanded;
        }

        private void CollapseArrayPanel()
        {
            _pnlArrayView.Visible = false;
            _btnShowArray.Text    = "▼  Показати весь масив";
            this.Height           = FormHeightNormal;
        }
        
        private void SetStatus(string text, Color foreColor)
        {
            _lblStatus.Text      = text;
            _lblStatus.ForeColor = foreColor;
        }

        private static void ShowError(string message) =>
            MessageBox.Show(message, "Помилка введення",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
