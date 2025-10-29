using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MFCServer1
{
    public partial class InspectionDetailForm : Form
    {
        public InspectionDetailForm(ServerMonitor.InspectionRecord rec)
        {
            InitializeComponent();

            // 데이터 표시
            lblTimeVal.Text = rec.Time.ToString("yyyy-MM-dd HH:mm:ss");
            lblResultVal.Text = rec.Result;
            lblReasonVal.Text = rec.Reason;
            lblTopPathVal.Text = rec.TopPath;
            lblSidePathVal.Text = rec.SidePath;

            // 색상만 변경 (굵기 동일)
            if (rec.Result.Contains("비정상") || rec.Result.Contains("에러"))
            {
                lblResultVal.ForeColor = Color.Red;
            }
            else if (rec.Result.Contains("정상"))
            {
                lblResultVal.ForeColor = Color.Green;
            }
            else
            {
                lblResultVal.ForeColor = Color.Black;
            }

            // 이미지 로드
            if (!string.IsNullOrEmpty(rec.TopPath) && File.Exists(rec.TopPath))
            {
                try { picTopLarge.Image = LoadImageNoLock(rec.TopPath); } catch { }
            }

            if (!string.IsNullOrEmpty(rec.SidePath) && File.Exists(rec.SidePath))
            {
                try { picSideLarge.Image = LoadImageNoLock(rec.SidePath); } catch { }
            }

            // 닫기 버튼 이벤트 연결 (디자이너에서는 호출 안함)
            btnClose.Click += BtnClose_Click;
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 파일 잠금 없이 이미지 로드
        private Image LoadImageNoLock(string path)
        {
            using (var fs = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite))
            {
                var ms = new MemoryStream();
                fs.CopyTo(ms);
                ms.Position = 0;
                return Image.FromStream(ms);
            }
        }
    }
}
