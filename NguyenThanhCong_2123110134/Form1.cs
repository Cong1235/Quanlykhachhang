using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Globalization;
// Thêm thư viện Excel (Cần add Reference trước)
using Excel = Microsoft.Office.Interop.Excel;

namespace Form1
{
    public partial class Form1 : Form
    {
        string strConnect = @"Data Source=DESKTOP-CNKKNT7;Initial Catalog=sale;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
            pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadData();
            ClearInput();
        }

        // ================= 1. LOAD DỮ LIỆU =================
        private void LoadComboBox()
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT id, name FROM areas", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbArea.DataSource = dt;
                    cbArea.DisplayMember = "name";
                    cbArea.ValueMember = "id";
                    cbArea.SelectedIndex = -1;
                }
                catch { }
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT c.id, c.name, a.name AS AreaName, c.id_area, c.avatar,
                                   c.phone, c.email, c.address, c.birthday, c.gender
                                   FROM customer c LEFT JOIN areas a ON c.id_area = a.id";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomer.DataSource = dt;
                    FormatGrid();
                }
                catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
            }
        }

        private void FormatGrid()
        {
            if (dgvCustomer.Columns.Count > 0)
            {
                dgvCustomer.Columns["id"].HeaderText = "Mã KH";
                dgvCustomer.Columns["name"].HeaderText = "Họ tên";
                dgvCustomer.Columns["AreaName"].HeaderText = "Khu vực";
                dgvCustomer.Columns["phone"].HeaderText = "SĐT";
                dgvCustomer.Columns["email"].HeaderText = "Email";
                dgvCustomer.Columns["address"].HeaderText = "Địa chỉ";
                dgvCustomer.Columns["birthday"].HeaderText = "Ngày sinh";
                dgvCustomer.Columns["gender"].HeaderText = "Giới tính";
                // Ẩn các cột không cần thiết khi hiển thị
                dgvCustomer.Columns["id_area"].Visible = false;
                dgvCustomer.Columns["avatar"].Visible = false;
            }
        }

        // ================= 2. XỬ LÝ ẢNH =================
        private byte[] ImageToByte()
        {
            if (pbAvatar.Image == null) return null;
            using (MemoryStream ms = new MemoryStream())
            using (Bitmap bmp = new Bitmap(pbAvatar.Image))
            {
                bmp.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private Image ByteToImage(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            using (MemoryStream ms = new MemoryStream(data))
            {
                return new Bitmap(ms);
            }
        }

        // ================= 3. VALIDATION =================
        private void ClearInput()
        {
            tbId.Clear(); tbId.ReadOnly = false; tbId.BackColor = Color.White;
            tbName.Clear(); tbPhone.Clear(); tbEmail.Clear(); tbAddress.Clear();
            if (pbAvatar.Image != null) { pbAvatar.Image.Dispose(); pbAvatar.Image = null; }
            cbArea.SelectedIndex = -1; dtpBirth.Value = DateTime.Now; rbNam.Checked = true;
        }

        private bool IsValidInput()
        {
            if (string.IsNullOrWhiteSpace(tbId.Text)) { MessageBox.Show("Nhập Mã KH!"); tbId.Focus(); return false; }
            if (string.IsNullOrWhiteSpace(tbName.Text)) { MessageBox.Show("Nhập Tên!"); tbName.Focus(); return false; }

            if (!Regex.IsMatch(tbPhone.Text, @"^0\d{9}$"))
            {
                MessageBox.Show("SĐT phải 10 số, bắt đầu bằng 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!Regex.IsMatch(tbName.Text, @"^[\p{L}\s]+$"))
            {
                MessageBox.Show("Tên chỉ chứa chữ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!Regex.IsMatch(tbEmail.Text, @"^[a-zA-Z0-9.]+@gmail\.com$"))
            {
                MessageBox.Show("Email phải là @gmail.com!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!Regex.IsMatch(tbAddress.Text, @"^[\p{L}0-9\s]+$"))
            {
                MessageBox.Show("Địa chỉ không chứa ký tự đặc biệt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private string FormatProperCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.Trim().ToLower());
        }

        private void AddParams(SqlCommand cmd)
        {
            cmd.Parameters.Add("@id", SqlDbType.BigInt).Value = long.Parse(tbId.Text);
            cmd.Parameters.AddWithValue("@name", FormatProperCase(tbName.Text));
            cmd.Parameters.AddWithValue("@id_area", cbArea.SelectedValue ?? DBNull.Value);
            cmd.Parameters.Add("@avatar", SqlDbType.VarBinary).Value = (object)ImageToByte() ?? DBNull.Value;
            cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
            cmd.Parameters.AddWithValue("@email", tbEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@address", tbAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@birthday", dtpBirth.Value);
            cmd.Parameters.AddWithValue("@gender", rbNam.Checked ? "Nam" : "Nữ");
        }

        private void HandleSqlError(SqlException ex)
        {
            if (ex.Number == 547) MessageBox.Show("Dữ liệu sai định dạng (SĐT/Email)!", "Lỗi DB");
            else if (ex.Number == 2601 || ex.Number == 2627) MessageBox.Show("Dữ liệu bị trùng ID hoặc SDT hoặc Email!", "Trùng lặp");
            else if (ex.Number == 50000) MessageBox.Show("Ảnh đã tồn tại!", "Trùng Ảnh");
            else MessageBox.Show("Lỗi SQL: " + ex.Message);
        }

        // ================= 4. CRUD BUTTONS =================
        private void btNew_Click(object sender, EventArgs e)
        {
            if (!IsValidInput()) return;
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    string sql = @"INSERT INTO customer (id,name,id_area,avatar,phone,email,address,birthday,gender)
                                   VALUES (@id,@name,@id_area,@avatar,@phone,@email,@address,@birthday,@gender)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    AddParams(cmd);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm thành công!");
                    LoadData(); ClearInput();
                }
                catch (SqlException ex) { HandleSqlError(ex); }
            }
        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            if (!tbId.ReadOnly) { MessageBox.Show("Chọn khách hàng cần sửa!"); return; }
            if (!IsValidInput()) return;
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    string sql = @"UPDATE customer SET name=@name, id_area=@id_area, avatar=@avatar, 
                                   phone=@phone, email=@email, address=@address, birthday=@birthday, gender=@gender 
                                   WHERE id=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    AddParams(cmd);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Sửa thành công!");
                    LoadData();
                }
                catch (SqlException ex) { HandleSqlError(ex); }
            }
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbId.Text)) return;
            if (MessageBox.Show("Xác nhận xóa?", "Hỏi", MessageBoxButtons.YesNo) == DialogResult.No) return;
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM customer WHERE id=@id", conn);
                    cmd.Parameters.Add("@id", SqlDbType.BigInt).Value = long.Parse(tbId.Text);
                    if (cmd.ExecuteNonQuery() > 0) { MessageBox.Show("Đã xóa!"); LoadData(); ClearInput(); }
                    else MessageBox.Show("Không tìm thấy ID!");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
            }
        }

        private void btRead_Click(object sender, EventArgs e) => ClearInput();
        private void btExit_Click(object sender, EventArgs e) => Application.Exit();

        private void btUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog o = new OpenFileDialog() { Filter = "Image|*.jpg;*.png;*.jpeg" })
            {
                if (o.ShowDialog() == DialogResult.OK)
                {
                    if (pbAvatar.Image != null) pbAvatar.Image.Dispose();
                    using (var temp = Image.FromFile(o.FileName)) { pbAvatar.Image = new Bitmap(temp); }
                }
            }
        }

        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvCustomer.Rows[e.RowIndex];
            tbId.Text = r.Cells["id"].Value.ToString(); tbId.ReadOnly = true; tbId.BackColor = Color.LightGray;
            tbName.Text = r.Cells["name"].Value.ToString();
            cbArea.SelectedValue = r.Cells["id_area"].Value ?? -1;
            if (pbAvatar.Image != null) pbAvatar.Image.Dispose();
            pbAvatar.Image = r.Cells["avatar"].Value != DBNull.Value ? ByteToImage((byte[])r.Cells["avatar"].Value) : null;
            tbPhone.Text = r.Cells["phone"].Value?.ToString();
            tbEmail.Text = r.Cells["email"].Value?.ToString();
            tbAddress.Text = r.Cells["address"].Value?.ToString();
            dtpBirth.Value = r.Cells["birthday"].Value != DBNull.Value ? Convert.ToDateTime(r.Cells["birthday"].Value) : DateTime.Now;
            rbNam.Checked = r.Cells["gender"].Value?.ToString() == "Nam";
            rbNu.Checked = !rbNam.Checked;
        }

        // ================= 5. CHỨC NĂNG XUẤT EXCEL (MỚI) =================
        private void btExcel_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dữ liệu không
            if (dgvCustomer.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mở hộp thoại lưu file
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel 2019|*.xlsx|Excel 2003|*.xls";
            sfd.FileName = "DanhSachKhachHang.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                // Khởi tạo đối tượng Excel
                Excel.Application app = null;
                Excel.Workbook wb = null;
                Excel.Worksheet ws = null;

                try
                {
                    app = new Excel.Application();
                    wb = app.Workbooks.Add(Type.Missing);
                    ws = (Excel.Worksheet)wb.Sheets[1];
                    ws.Name = "Khách Hàng";

                    // 1. Tạo tiêu đề cột (Header)
                    // Lưu ý: Excel bắt đầu từ dòng 1, cột 1 (không phải 0)
                    int colIndex = 1;
                    for (int i = 0; i < dgvCustomer.Columns.Count; i++)
                    {
                        // Chỉ xuất các cột đang hiển thị (Visible = true)
                        if (dgvCustomer.Columns[i].Visible)
                        {
                            ws.Cells[1, colIndex] = dgvCustomer.Columns[i].HeaderText;
                            // Tô đậm tiêu đề
                            ws.Cells[1, colIndex].Font.Bold = true;
                            ws.Cells[1, colIndex].Interior.Color = Color.LightYellow;
                            colIndex++;
                        }
                    }

                    // 2. Đổ dữ liệu (Rows)
                    for (int i = 0; i < dgvCustomer.Rows.Count; i++)
                    {
                        colIndex = 1;
                        for (int j = 0; j < dgvCustomer.Columns.Count; j++)
                        {
                            if (dgvCustomer.Columns[j].Visible)
                            {
                                // Lấy giá trị ô, nếu null thì để trống
                                var cellValue = dgvCustomer.Rows[i].Cells[j].Value;

                                // Xử lý ngày tháng để hiển thị đẹp
                                if (dgvCustomer.Columns[j].Name == "birthday" && cellValue != DBNull.Value)
                                {
                                    ws.Cells[i + 2, colIndex] = Convert.ToDateTime(cellValue).ToString("dd/MM/yyyy");
                                }
                                else
                                {
                                    ws.Cells[i + 2, colIndex] = cellValue != null ? cellValue.ToString() : "";
                                }
                                colIndex++;
                            }
                        }
                    }

                    // Tự động chỉnh độ rộng cột
                    ws.Columns.AutoFit();

                    // Lưu file
                    wb.SaveAs(sfd.FileName);

                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // Dọn dẹp tài nguyên Excel (Rất quan trọng)
                    if (wb != null) wb.Close(false);
                    if (app != null) app.Quit();

                    releaseObject(ws);
                    releaseObject(wb);
                    releaseObject(app);
                }
            }
        }

        // Hàm dọn dẹp bộ nhớ Excel
        private void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
    }
}