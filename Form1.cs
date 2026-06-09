using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace gus_agus
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=database1;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");

        public Form1()
        {
            InitializeComponent();
            bind_data();
        }

        private void bind_data()
        {
            SqlCommand cmd = new SqlCommand("Select id,fname AS namadepan,lname AS namabelakang,nilai from database1", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dt.Clear();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("tahoma", 12, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("arial", 12);
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap imagebmp = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(imagebmp, new Rectangle(0, 0, imagebmp.Width, imagebmp.Height));
            e.Graphics.DrawImage(imagebmp, 120, 0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Silakan pilih atau masukkan ID data yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "UPDATE database1 SET fname = @namadepan, lname = @namabelakang, nilai = @nilai WHERE id = @id";

            using (SqlCommand cmd3 = new SqlCommand(query, con))
            {
                cmd3.Parameters.AddWithValue("@id", txtID.Text.Trim());
                cmd3.Parameters.AddWithValue("@namadepan", txtdepan.Text.Trim());
                cmd3.Parameters.AddWithValue("@namabelakang", txtbelakang.Text.Trim());
                cmd3.Parameters.AddWithValue("@nilai", txtnilai.Text.Trim());

                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    int v = cmd3.ExecuteNonQuery();

                    if (v > 0)
                    {
                        MessageBox.Show("Data berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Gagal mengupdate. ID tidak ditemukan!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan saat update:\n" + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }

            bind_data();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd2 = new SqlCommand("INSERT INTO database1 (id, fname, lname, nilai) VALUES (@id, @namadepan, @namabelakang, @nilai)", con);
            cmd2.Parameters.AddWithValue("@id", txtID.Text);
            cmd2.Parameters.AddWithValue("@namadepan", txtdepan.Text);
            cmd2.Parameters.AddWithValue("@namabelakang", txtbelakang.Text);
            cmd2.Parameters.AddWithValue("@nilai", txtnilai.Text);

            con.Open();
            cmd2.ExecuteNonQuery();
            con.Close();
            bind_data();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtdepan.Clear();
            txtbelakang.Clear();
            txtnilai.Clear();
            txtcari.Clear();

            txtID.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (PrintPreviewDialog ppd = new PrintPreviewDialog())
            {
                ppd.Document = printDocument1;
                ppd.WindowState = FormWindowState.Maximized;
                ppd.ShowDialog();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Pilih data di tabel dulu, le!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show("Yakin mau hapus data dengan ID " + txtID.Text + "?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
            {
                try
                {
                    using (SqlCommand perintahHapus = new SqlCommand("DELETE FROM database1 WHERE id=@id", con))
                    {
                        perintahHapus.Parameters.AddWithValue("@id", txtID.Text);

                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }

                        perintahHapus.ExecuteNonQuery();
                    }

                    txtID.Clear();
                    bind_data();
                    MessageBox.Show("Data berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtcari.Text.Trim()))
            {
                bind_data();
                return;
            }

            string query = "SELECT id AS [id], fname AS [nama depan], lname AS [nama belakang], nilai AS [nilai] FROM database1 WHERE fname LIKE @cari OR lname LIKE @cari";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@cari", "%" + txtcari.Text.Trim() + "%");

                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan saat memproses data:\n" + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells[0].Value != null)
                {
                    txtID.Text = row.Cells[0].Value.ToString();
                }

                if (row.Cells[1].Value != null)
                {
                    txtdepan.Text = row.Cells[1].Value.ToString();
                }

                if (row.Cells[2].Value != null)
                {
                    txtbelakang.Text = row.Cells[2].Value.ToString();
                }

                if (row.Cells[3].Value != null)
                {
                    txtnilai.Text = row.Cells[3].Value.ToString();
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}