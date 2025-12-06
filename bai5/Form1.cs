using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;


namespace bai5
{
    public partial class Form1 : Form
    {
        // Biến toàn cục lưu đường dẫn file đang mở.
        private string currentFilePath = null;

        // Các giá trị Size Font theo yêu cầu (8 -> 72)
        private readonly int[] StandardFontSizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };

        public Form1()
        {
            InitializeComponent();
            // Gắn sự kiện TextChanged cho RichTextBox ngay khi khởi tạo
            // CHÚ Ý: Đảm bảo bạn đã khai báo richText.TextChanged += new ... trong Designer nếu bạn xóa dòng này
            this.richText.TextChanged += new System.EventHandler(this.richText_TextChanged);

            // Gắn sự kiện cho ComboBoxes (cần phải tự thêm trong code nếu Designer chưa làm)
            this.cmbFonts.SelectedIndexChanged += new System.EventHandler(this.cmb_SelectedIndexChanged);
            this.cmbSize.SelectedIndexChanged += new System.EventHandler(this.cmb_SelectedIndexChanged);

            // Gắn sự kiện cho Menu Định dạng
            this.mnuFormat.Click += new System.EventHandler(this.mnuFormat_Click);
        }

        // ====================================================================
        // KHỞI TẠO FORM VÀ ĐẾM TỪ (Yêu cầu 2.1 & 2.6)
        // ====================================================================

        private void Form1_Load(object sender, EventArgs e)
        {
            // 2.1.1: Tạo dữ liệu cho ComboBox Font: chứa tất cả các Font chữ của hệ thống
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                cmbFonts.Items.Add(font.Name);
            }

            // 2.1.2: Tạo dữ liệu cho ComboBox Size
            foreach (int size in StandardFontSizes)
            {
                cmbSize.Items.Add(size.ToString());
            }

            // 2.1.3: Tạo giá trị mặc định ban đầu là Font Tahoma, Size 14
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = "14";
            richText.Font = new Font("Tahoma", 14);

            // Khởi tạo hiển thị số từ
            UpdateWordCount();
        }

        // 2.6: Thanh trạng thái hiển thị tổng số từ của văn bản
        private void richText_TextChanged(object sender, EventArgs e)
        {
            UpdateWordCount();
        }

        private void UpdateWordCount()
        {
            // Tách văn bản thành mảng từ và loại bỏ các chuỗi rỗng
            string[] words = richText.Text.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            int wordCount = words.Length;

            // Cập nhật StatusStrip
            lblWordCount.Text = $"Tổng số từ: {wordCount}";
        }

        // ====================================================================
        // CHỨC NĂNG HỆ THỐNG (Yêu cầu 2.2, 2.3, 2.4, Thoát)
        // ====================================================================

        // 2.2: Tạo văn bản mới (Menu/Button)
        private void btnNew_Click(object sender, EventArgs e)
        {
            richText.Clear(); // Xóa nội dung hiện có trên RichTextBox

            // Tạo lại các giá trị mặc định
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = "14";
            richText.Font = new Font("Tahoma", 14);

            currentFilePath = null; // Đặt lại là văn bản chưa lưu
            UpdateWordCount();
        }

        // 2.3: Mở tập tin (Menu/Button)
        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            // Cho phép người dùng chọn tập tin văn bản (*.txt hoặc *.rtf)
            openDlg.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                // Xác định loại file để LoadFile()
                RichTextBoxStreamType type = RichTextBoxStreamType.RichText;
                if (openDlg.FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    type = RichTextBoxStreamType.PlainText;
                }

                try
                {
                    // Để load file sử dụng richText.LoadFile(….);
                    richText.LoadFile(openDlg.FileName, type);
                    currentFilePath = openDlg.FileName; // Lưu đường dẫn file
                    UpdateWordCount();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi mở tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 2.4: Lưu nội dung văn bản (Menu/Button)
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                // Văn bản mới và chưa lưu lần nào: hiển thị hộp thoại SaveFileDialog
                SaveFileDialog saveDlg = new SaveFileDialog();
                saveDlg.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveDlg.DefaultExt = "rtf"; // Kiểu tập tin cần lưu là *.rtf

                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveDlg.FileName;
                    // Để Save file sử dụng richText.SaveFile(….);
                    richText.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu văn bản thành công.", "Thông báo");
                }
            }
            else
            {
                // Văn bản đã được mở trước đó: lưu đè
                richText.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu văn bản thành công.", "Thông báo"); // Thông báo thành công
            }
        }

        // Thoát
        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ====================================================================
        // CHỨC NĂNG ĐỊNH DẠNG (FORMATTING)
        // ====================================================================

        // Thay đổi Font hoặc Size qua ComboBox
        private void cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFontAndSize();
        }

        private void ApplyFontAndSize()
        {
            // Kiểm tra và chuyển đổi size
            if (cmbFonts.SelectedItem != null && float.TryParse(cmbSize.SelectedItem?.ToString(), out float fontSize))
            {
                string fontName = cmbFonts.SelectedItem.ToString();

                // Lấy style và color hiện tại của vùng chọn
                Font currentFont = richText.SelectionFont ?? richText.Font;

                // Tạo Font mới với style hiện tại
                Font newFont = new Font(fontName, fontSize, currentFont.Style);

                // Áp dụng Font mới cho vùng đang được chọn
                richText.SelectionFont = newFont;
            }
        }

        // 2.5: Nút B, I, U (Chức năng In Đậm, In Nghiêng, Gạch Dưới)
        private void ToggleFontStyle(object sender, FontStyle styleToToggle)
        {
            Font currentFont = richText.SelectionFont ?? richText.Font;
            FontStyle newStyle = currentFont.Style;

            // Tùy thuộc vào trạng thái của nút để xử lý nội dung của vùng văn bản đang được chọn
            if (currentFont.Style.HasFlag(styleToToggle))
            {
                newStyle &= ~styleToToggle; // Bỏ style
            }
            else
            {
                newStyle |= styleToToggle; // Thêm style
            }

            // Áp dụng Font mới cho vùng chọn
            richText.SelectionFont = new Font(currentFont, newStyle);
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(sender, FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(sender, FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(sender, FontStyle.Underline);
        }

        // Khi click vào menu Định dạng: gọi FontDialog (Yêu cầu 8)
        private void mnuFormat_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            // Gán Font và Color hiện tại của vùng chọn
            fontDlg.Font = richText.SelectionFont ?? richText.Font;
            fontDlg.Color = richText.SelectionColor;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.SelectionColor = fontDlg.Color;
                richText.SelectionFont = fontDlg.Font;
            }
        }
    }
}