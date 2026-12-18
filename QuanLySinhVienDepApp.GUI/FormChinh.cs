using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVienDepApp.GUI;

public partial class FormChinh : Form
{
    private readonly SinhVienBLL sinhVienBLL = new();
    private readonly KhoaBLL khoaBLL = new();
    private int? idDangSua;

    private readonly TextBox txtMaSV = new();
    private readonly TextBox txtHoTen = new();
    private readonly DateTimePicker dtpNgaySinh = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
    private readonly RadioButton rdoNam = new() { Text = "Nam", Checked = true, AutoSize = true };
    private readonly RadioButton rdoNu = new() { Text = "Nữ", AutoSize = true };
    private readonly ComboBox cboKhoa = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button btnThemKhoa = new() { Text = "+", Width = 36 };
    private readonly TextBox txtDiemTB = new();
    private readonly Button btnThem = new() { Text = "Thêm" };
    private readonly Button btnSua = new() { Text = "Sửa" };
    private readonly Button btnXoa = new() { Text = "Xóa" };
    private readonly Button btnLamMoi = new() { Text = "Làm mới" };
    private readonly DataGridView dgvSinhVien = new()
    {
        ReadOnly = true,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false
    };
    private readonly ToolStripStatusLabel lblTrangThai = new("Sẵn sàng");
    private readonly ToolStripStatusLabel lblTongSo = new("Tổng số sinh viên: 0");

    public FormChinh()
    {
        InitializeComponent();
        BuildLayout();

        Load += FormChinh_Load;
        btnThemKhoa.Click += btnThemKhoa_Click;
        btnThem.Click += btnThem_Click;
        btnSua.Click += btnSua_Click;
        btnXoa.Click += btnXoa_Click;
        btnLamMoi.Click += (_, _) => LamMoiForm();
        dgvSinhVien.CellClick += dgvSinhVien_CellClick;
        dgvSinhVien.CellFormatting += dgvSinhVien_CellFormatting;
    }

    private void BuildLayout()
    {
        Text = "Quản Lý Sinh Viên - Mô Hình 3 Lớp";
        ClientSize = new Size(1240, 700);
        MinimumSize = new Size(1020, 620);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);

        var lblTitle = new Label
        {
            Text = "QUẢN LÝ THÔNG TIN SINH VIÊN",
            Dock = DockStyle.Top,
            Height = 56,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 78, 162),
            BackColor = Color.FromArgb(232, 241, 252)
        };

        var grp = new GroupBox
        {
            Text = "Thông Tin Sinh Viên",
            Location = new Point(16, 72),
            Size = new Size(370, 580),
            Font = new Font("Segoe UI", 9.5f),
            BackColor = Color.White,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
        };

        int y = 30;
        void AddField(string text, Control ctrl, int width = 330)
        {
            grp.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(18, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(55, 65, 81)
            });
            ctrl.Location = new Point(18, y + 23);
            ctrl.Width = width;
            ctrl.Font = new Font("Segoe UI", 10f);
            grp.Controls.Add(ctrl);
            y += 66;
        }

        AddField("Mã Số SV:", txtMaSV);
        AddField("Họ Tên:", txtHoTen);
        AddField("Ngày sinh:", dtpNgaySinh);

        grp.Controls.Add(new Label
        {
            Text = "Giới tính:",
            Location = new Point(18, y),
            AutoSize = true,
            ForeColor = Color.FromArgb(55, 65, 81)
        });
        rdoNam.Location = new Point(18, y + 25);
        rdoNu.Location = new Point(115, y + 25);
        rdoNam.Font = rdoNu.Font = new Font("Segoe UI", 9.5f);
        grp.Controls.AddRange([rdoNam, rdoNu]);
        y += 62;

        grp.Controls.Add(new Label
        {
            Text = "Khoa:",
            Location = new Point(18, y),
            AutoSize = true,
            ForeColor = Color.FromArgb(55, 65, 81)
        });
        cboKhoa.Location = new Point(18, y + 23);
        cboKhoa.Width = 282;
        cboKhoa.Font = new Font("Segoe UI", 9.5f);

        btnThemKhoa.Location = new Point(308, y + 22);
        btnThemKhoa.Size = new Size(40, cboKhoa.PreferredHeight);
        btnThemKhoa.Padding = Padding.Empty;
        btnThemKhoa.TextAlign = ContentAlignment.MiddleCenter;
        btnThemKhoa.FlatStyle = FlatStyle.Flat;
        btnThemKhoa.BackColor = Color.FromArgb(245, 188, 0);
        btnThemKhoa.ForeColor = Color.Black;
        btnThemKhoa.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        grp.Controls.AddRange([cboKhoa, btnThemKhoa]);
        y += 66;

        AddField("Điểm TB:", txtDiemTB, 150);

        void StyleButton(Button btn, Color bg, Color fg, int x, int top)
        {
            btn.Location = new Point(x, top);
            btn.Size = new Size(158, 44);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        int btnY = y + 6;
        StyleButton(btnThem, Color.FromArgb(22, 163, 74), Color.White, 18, btnY);
        StyleButton(btnSua, Color.FromArgb(37, 99, 235), Color.White, 190, btnY);
        StyleButton(btnXoa, Color.FromArgb(220, 38, 38), Color.White, 18, btnY + 54);
        StyleButton(btnLamMoi, Color.FromArgb(100, 116, 139), Color.White, 190, btnY + 54);
        grp.Controls.AddRange([btnThem, btnSua, btnXoa, btnLamMoi]);

        dgvSinhVien.Location = new Point(402, 72);
        dgvSinhVien.Size = new Size(822, 580);
        dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSinhVien.BackgroundColor = Color.White;
        dgvSinhVien.BorderStyle = BorderStyle.FixedSingle;
        dgvSinhVien.EnableHeadersVisualStyles = false;
        dgvSinhVien.ColumnHeadersHeight = 36;
        dgvSinhVien.RowTemplate.Height = 30;
        dgvSinhVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 99, 235);
        dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        dgvSinhVien.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
        dgvSinhVien.DataBindingComplete += (_, _) =>
        {
            if (dgvSinhVien.Columns["Id"] is { } cId) cId.FillWeight = 45;
            if (dgvSinhVien.Columns["MaSV"] is { } cMa) cMa.FillWeight = 95;
            if (dgvSinhVien.Columns["HoTen"] is { } cTen) cTen.FillWeight = 160;
            if (dgvSinhVien.Columns["NgaySinh"] is { } cNgay) { cNgay.DefaultCellStyle.Format = "dd/MM/yyyy"; cNgay.FillWeight = 95; }
            if (dgvSinhVien.Columns["GioiTinh"] is { } cGt) cGt.FillWeight = 70;
            if (dgvSinhVien.Columns["DiemTB"] is { } cDiem) cDiem.FillWeight = 70;
            if (dgvSinhVien.Columns["Khoa"] is { } cKhoa) cKhoa.FillWeight = 140;
        };

        var status = new StatusStrip { BackColor = Color.White };
        lblTrangThai.Spring = false;
        lblTongSo.Spring = true;
        lblTongSo.TextAlign = ContentAlignment.MiddleRight;
        status.Items.Add(lblTrangThai);
        status.Items.Add(lblTongSo);

        Controls.AddRange([dgvSinhVien, grp, lblTitle, status]);
    }



    private void FormChinh_Load(object? sender, EventArgs e)
    {
        LayDanhSachKhoa();
        LamMoiForm();
        LayDanhSachSinhVien();
    }

    private void LayDanhSachKhoa()
    {
        try
        {
            var dsKhoa = khoaBLL.LayDanhSach();
            cboKhoa.DataSource = null;
            cboKhoa.DataSource = dsKhoa;
            cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboKhoa.ValueMember = nameof(Khoa.Id);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LayDanhSachSinhVien()
    {
        try
        {
            var dsSV = sinhVienBLL.LayDanhSach();
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = dsSV;
            lblTongSo.Text = $"Tổng số sinh viên: {dsSV.Count}";
            lblTrangThai.Text = "Sẵn sàng";
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Lỗi kết nối CSDL";
            MessageBox.Show($"Không thể kết nối CSDL:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LamMoiForm()
    {
        txtMaSV.Clear();
        txtHoTen.Clear();
        txtDiemTB.Clear();
        dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        rdoNam.Checked = true;
        if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
        txtMaSV.Enabled = true;
        idDangSua = null;
        dgvSinhVien.ClearSelection();
    }

    private void btnThemKhoa_Click(object? sender, EventArgs e)
    {
        using var frm = new FormThemKhoa();
        if (frm.ShowDialog() != DialogResult.OK) return;
        try
        {
            khoaBLL.ThemMoi(frm.TenKhoaMoi ?? "", null, null);
            LayDanhSachKhoa();
            MessageBox.Show("Thêm khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        try
        {
            int khoaId = cboKhoa.SelectedValue is int id ? id : 0;
            sinhVienBLL.ThemMoi(txtMaSV.Text, txtHoTen.Text, dtpNgaySinh.Value, rdoNam.Checked ? "Nam" : "Nữ", khoaId, txtDiemTB.Text);
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiForm();
            LayDanhSachSinhVien();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!idDangSua.HasValue) throw new Exception("Vui lòng chọn sinh viên cần sửa.");
            int khoaId = cboKhoa.SelectedValue is int id ? id : 0;
            sinhVienBLL.CapNhat(idDangSua.Value, txtMaSV.Text, txtHoTen.Text, dtpNgaySinh.Value, rdoNam.Checked ? "Nam" : "Nữ", khoaId, txtDiemTB.Text);
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiForm();
            LayDanhSachSinhVien();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!idDangSua.HasValue) throw new Exception("Vui lòng chọn sinh viên cần xóa.");
            if (MessageBox.Show($"Xóa sinh viên \"{txtHoTen.Text}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            sinhVienBLL.Xoa(idDangSua.Value);
            MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiForm();
            LayDanhSachSinhVien();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv) return;
        idDangSua = sv.Id;
        txtMaSV.Text = sv.MaSV;
        txtMaSV.Enabled = false;
        txtHoTen.Text = sv.HoTen;
        dtpNgaySinh.Value = sv.NgaySinh;
        rdoNam.Checked = sv.GioiTinh == "Nam";
        rdoNu.Checked = sv.GioiTinh == "Nữ";
        cboKhoa.SelectedValue = sv.KhoaId;
        txtDiemTB.Text = sv.DiemTB?.ToString() ?? "";
    }

    private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var col = dgvSinhVien.Columns[e.ColumnIndex];
        if (col.DataPropertyName == nameof(SinhVien.Khoa) && dgvSinhVien.Rows[e.RowIndex].DataBoundItem is SinhVien sv)
        {
            e.Value = sv.Khoa?.TenKhoa ?? "";
            e.FormattingApplied = true;
        }
        else if (col.DataPropertyName == nameof(SinhVien.DiemTB) && e.Value == null)
        {
            e.Value = "Chưa có";
            e.FormattingApplied = true;
        }
    }
}
