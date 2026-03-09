using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GiuaKi_De9
{
    public partial class De9 : Form
    {
        private SinhVien[] mang = new SinhVien[100];
        private int dem = 0;
        private int thutumangchon = -1;
        public De9()
        {
            InitializeComponent();
            dGVDuLieu.ColumnCount = 2;
            dGVDuLieu.Columns[0].Name = "MSSV";
            dGVDuLieu.Columns[1].Name = "Tên SV";
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();
            string ten = txtTenSV.Text.Trim();

            if (mssv == "" || ten == "")
            {
                MessageBox.Show("Nhập đầy đủ thông tin");
                return;
            }

            mang[dem] = new SinhVien(mssv, ten);
            dem++;

            HienThiMang();

            txtMSSV.Clear();
            txtTenSV.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (thutumangchon < 0 || thutumangchon >= dem)
            {
                MessageBox.Show("Vui lòng chọn một hàng để sửa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mssv = txtMSSV.Text.Trim();
            string ten = txtTenSV.Text.Trim();

            mang[thutumangchon].MSSV = mssv;
            mang[thutumangchon].Ten = ten;

            HienThiMang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (thutumangchon == -1)
            {
                MessageBox.Show("Chọn sinh viên cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (int i = thutumangchon; i < dem - 1; i++)
            {
                mang[i] = mang[i + 1];
            }

            dem--;

            HienThiMang();

            txtMSSV.Clear();
            txtTenSV.Clear();
        }

        private void De9_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có muốn thoát?", "Thoát", MessageBoxButtons.YesNo);

            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
        private void HienThiMang()
        {
            dGVDuLieu.Rows.Clear();

            for (int i = 0; i < dem; i++)
            {
                dGVDuLieu.Rows.Add(mang[i].MSSV, mang[i].Ten);
            }
        }

        private void dGVDuLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            thutumangchon = e.RowIndex;

            if (thutumangchon >= 0 && thutumangchon < dem)
            {
                txtMSSV.Text = mang[thutumangchon].MSSV;
                txtTenSV.Text = mang[thutumangchon].Ten;
            }
        }
        private void txtTenSV_TextChanged(object sender, EventArgs e)
        {


        }

        private void txtMSSV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
