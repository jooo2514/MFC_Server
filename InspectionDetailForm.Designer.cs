using System.Windows.Forms;
using System.Drawing;

namespace MFCServer1
{
    partial class InspectionDetailForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeader;

        private Label lblTime;
        private Label lblResult;
        private Label lblReason;
        private Label lblTopPath;
        private Label lblSidePath;

        private Label lblTimeVal;
        private Label lblResultVal;
        private Label lblReasonVal;
        private Label lblTopPathVal;
        private Label lblSidePathVal;

        private PictureBox picTopLarge;
        private PictureBox picSideLarge;

        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.Text = "검사 상세";
            this.ClientSize = new Size(1000, 600);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;

            // 헤더
            lblHeader = new Label();
            lblHeader.Text = "검사 상세";
            lblHeader.Font = new Font("맑은 고딕", 10f, FontStyle.Bold);
            lblHeader.ForeColor = Color.Black;
            lblHeader.AutoSize = false;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Location = new Point(10, 8);
            lblHeader.Size = new Size(200, 24);

            // 닫기 버튼
            btnClose = new Button();
            btnClose.Text = "닫기";
            btnClose.Location = new Point(900, 10);
            btnClose.Size = new Size(80, 28);
            // ❌ 여기서 이벤트 바로 연결 안 함 (디자이너 충돌 방지)

            Font labelTitleFont = new Font("맑은 고딕", 9.0f, FontStyle.Regular);
            Font labelValueFont = new Font("맑은 고딕", 9.0f, FontStyle.Regular);

            int leftTitleX = 20;
            int leftValueX = 100;
            int rowY = 40;
            int rowStep = 25;

            // 검사 시간
            lblTime = new Label();
            lblTime.Text = "검사 시간:";
            lblTime.Font = labelTitleFont;
            lblTime.ForeColor = Color.Black;
            lblTime.Location = new Point(leftTitleX, rowY);
            lblTime.AutoSize = true;

            lblTimeVal = new Label();
            lblTimeVal.Font = labelValueFont;
            lblTimeVal.ForeColor = Color.Black;
            lblTimeVal.Location = new Point(leftValueX, rowY);
            lblTimeVal.AutoSize = true;
            rowY += rowStep;

            // 최종 결과
            lblResult = new Label();
            lblResult.Text = "최종 결과:";
            lblResult.Font = labelTitleFont;
            lblResult.ForeColor = Color.Black;
            lblResult.Location = new Point(leftTitleX, rowY);
            lblResult.AutoSize = true;

            lblResultVal = new Label();
            lblResultVal.Font = labelValueFont;
            lblResultVal.ForeColor = Color.Black;
            lblResultVal.Location = new Point(leftValueX, rowY);
            lblResultVal.AutoSize = true;
            rowY += rowStep;

            // 사유
            lblReason = new Label();
            lblReason.Text = "사유:";
            lblReason.Font = labelTitleFont;
            lblReason.ForeColor = Color.Black;
            lblReason.Location = new Point(leftTitleX, rowY);
            lblReason.AutoSize = true;

            lblReasonVal = new Label();
            lblReasonVal.Font = labelValueFont;
            lblReasonVal.ForeColor = Color.Black;
            lblReasonVal.Location = new Point(leftValueX, rowY);
            lblReasonVal.Size = new Size(430, 40);
            lblReasonVal.AutoEllipsis = true;
            lblReasonVal.AutoSize = false;
            rowY += rowStep + 20;

            // TOP 경로
            lblTopPath = new Label();
            lblTopPath.Text = "TOP 경로:";
            lblTopPath.Font = labelTitleFont;
            lblTopPath.ForeColor = Color.Black;
            lblTopPath.Location = new Point(leftTitleX, rowY);
            lblTopPath.AutoSize = true;

            lblTopPathVal = new Label();
            lblTopPathVal.Font = new Font("맑은 고딕", 8.5f, FontStyle.Regular);
            lblTopPathVal.ForeColor = Color.DimGray;
            lblTopPathVal.Location = new Point(leftValueX, rowY);
            lblTopPathVal.Size = new Size(430, 18);
            lblTopPathVal.AutoEllipsis = true;
            lblTopPathVal.AutoSize = false;
            rowY += rowStep;

            // SIDE 경로
            lblSidePath = new Label();
            lblSidePath.Text = "SIDE 경로:";
            lblSidePath.Font = labelTitleFont;
            lblSidePath.ForeColor = Color.Black;
            lblSidePath.Location = new Point(leftTitleX, rowY);
            lblSidePath.AutoSize = true;

            lblSidePathVal = new Label();
            lblSidePathVal.Font = new Font("맑은 고딕", 8.5f, FontStyle.Regular);
            lblSidePathVal.ForeColor = Color.DimGray;
            lblSidePathVal.Location = new Point(leftValueX, rowY);
            lblSidePathVal.Size = new Size(430, 18);
            lblSidePathVal.AutoEllipsis = true;
            lblSidePathVal.AutoSize = false;

            // 큰 이미지 박스
            picTopLarge = new PictureBox();
            picTopLarge.BorderStyle = BorderStyle.FixedSingle;
            picTopLarge.Location = new Point(15, 200);
            picTopLarge.Size = new Size(460, 360);
            picTopLarge.SizeMode = PictureBoxSizeMode.Zoom;
            picTopLarge.BackColor = Color.Black;

            picSideLarge = new PictureBox();
            picSideLarge.BorderStyle = BorderStyle.FixedSingle;
            picSideLarge.Location = new Point(510, 200);
            picSideLarge.Size = new Size(460, 360);
            picSideLarge.SizeMode = PictureBoxSizeMode.Zoom;
            picSideLarge.BackColor = Color.Black;

            // 컨트롤 추가
            this.Controls.Add(lblHeader);
            this.Controls.Add(btnClose);
            this.Controls.Add(lblTime);
            this.Controls.Add(lblTimeVal);
            this.Controls.Add(lblResult);
            this.Controls.Add(lblResultVal);
            this.Controls.Add(lblReason);
            this.Controls.Add(lblReasonVal);
            this.Controls.Add(lblTopPath);
            this.Controls.Add(lblTopPathVal);
            this.Controls.Add(lblSidePath);
            this.Controls.Add(lblSidePathVal);
            this.Controls.Add(picTopLarge);
            this.Controls.Add(picSideLarge);
        }
    }
}
