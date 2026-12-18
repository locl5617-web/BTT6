using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySinhVienDepApp.GUI;

public partial class FormThemKhoa : Form
{
    private readonly TextBox txtTenKhoa = new() { Location = new Point(120, 22), Width = 220 };
    private readonly Button btnLuu = new() { Text = "Lưu", Location = new Point(120, 66), Width = 102, Height = 32 };
    private readonly Button btnHuy = new() { Text = "Hủy", Location = new Point(238, 66), Width = 102, Height = 32 };

    public string? TenKhoaMoi { get; private set; }

    public FormThemKhoa()
    {
        Text = "Thêm Khoa Mới";
        ClientSize = new Size(362, 122);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AcceptButton = btnLuu;
        CancelButton = btnHuy;

        Controls.Add(new Label { Text = "Tên Khoa:", Location = new Point(20, 26), AutoSize = true });
        Controls.Add(txtTenKhoa);
        Controls.Add(btnLuu);
        Controls.Add(btnHuy);

        btnLuu.Click += btnLuu_Click;
        btnHuy.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        string ten = txtTenKhoa.Text.Trim();
        if (string.IsNullOrWhiteSpace(ten))
        {
            MessageBox.Show("Vui lòng nhập tên Khoa!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenKhoa.Focus();
            return;
        }

        TenKhoaMoi = ten;
        DialogResult = DialogResult.OK;
        Close();
    }
}
