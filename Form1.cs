using QRUserInfo.Data;
using QRUserInfo.Models;
using System.IO;
using System.Windows.Forms;
namespace QRUserInfo
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!", "Validation Error");
                txtName.Focus();
                return false;
            }
            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the gender!", "Validation Error");
                cmbGender.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Id is required!", "Validation Error");
                txtId.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Email is required!", "Validation Error");
                txtEmail.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Phone Number is required!", "Validation Error");
                txtPhoneNumber.Focus();
                return false;
            }
            long phone;
            if (!long.TryParse(txtPhoneNumber.Text.Trim(), out phone))
            {
                MessageBox.Show("Phone Number must contain only digits!", "Validation Error");
                txtPhoneNumber.Focus();
                return false;
            }
            if(txtPhoneNumber.Text.Trim().Length!=10)
            {
                MessageBox.Show("Phone Number must be exactly 10 digits!");
                txtPhoneNumber.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Address is required!", "Validation Error");
                txtAddress.Focus();
                return false;
            }
            return true;
        }

        private Models.UserInfo CreateUserInfo()
        {
            return new Models.UserInfo
            {
                Name = txtName.Text.Trim(),
                DateOfBirth = dtpDOB.Value.ToString("yyyy-MM-dd"),
                Gender = cmbGender.SelectedItem.ToString(),
                FatherName = txtFatherName.Text.Trim(),
                MotherName = txtMotherName.Text.Trim(),
                Id = txtId.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                PhoneNumber = int.Parse(txtPhoneNumber.Text.Trim()),
                Address = txtAddress.Text.Trim()
            };
        }


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnGenerateQr_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            // 1. Create user object
            var user = new UserInfoEntity
            {
                Name = txtName.Text.Trim(),
                DateOfBirth = dtpDOB.Value.Date,
                Gender = cmbGender.SelectedItem.ToString(),
                FatherName = txtFatherName.Text.Trim(),
                MotherName = txtMotherName.Text.Trim(),
                Id = txtId.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                PhoneNumber = long.Parse(txtPhoneNumber.Text.Trim()),
                Address = txtAddress.Text.Trim(),
                CreatedAt = DateTime.Now
            };

            using (var db = new AppDbContext())
            {
                // 2. Save user first
                db.UserInfos.Add(user);
                db.SaveChanges(); // Generates UserId

                // 3. Generate QR text
                string qrText =
                    $"Name:{user.Name};" +
                    $"DOB:{user.DateOfBirth:yyyy-MM-dd};" +
                    $"Gender:{user.Gender};" +
                    $"Father:{user.FatherName};" +
                    $"Mother:{user.MotherName};" +
                    $"Id:{user.Id};" +
                    $"Email:{user.Email};" +
                    $"Phone:{user.PhoneNumber};" +
                    $"Address:{user.Address}";

                // 4. Generate QR Image (you already have this)
                Bitmap qrBitmap = GenerateQrBitmap(qrText);
                picQrCode.Image = qrBitmap;

                // 5. Convert QR Image → bytes
                byte[] qrBytes = ConvertImageToBytes(qrBitmap);

                // 6. Create QR entity
                var qrCode = new QRCodeEntity
                {
                    UserId = user.UserId,
                    QrData = qrText,
                    QrImageBytes = qrBytes,
                    CreatedAt = DateTime.Now
                };

                // 7. Save QR
                db.QRCodes.Add(qrCode);
                db.SaveChanges();
            }

            MessageBox.Show(
                "User information and QR code saved successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        private Bitmap GenerateQrBitmap(string qrText)
        {
            var qrGenerator = new QRCoder.QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(qrText, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.QRCode(qrData);
            return qrCode.GetGraphic(20);
        }



        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.Items.Add("Other");
        }
        private byte[] ConvertImageToBytes(Image image)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }
    }
}
