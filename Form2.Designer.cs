using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;

namespace MFCServer1
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        // 컨트롤 선언부
        private TabControl tabMain;
        private TabPage tabMonitor;
        private TabPage tabStats;

        private Panel panelKPIContainer;
        private Panel panelTotal;
        private Panel panelOk;
        private Panel panelNg;
        private Panel panelRate;

        private Label lblTotalTitle;
        private Label lblTotalValue;
        private Label lblOkTitle;
        private Label lblOkValue;
        private Label lblNgTitle;
        private Label lblNgValue;
        private Label lblRateTitle;
        private Label lblRateValue;

        private DataGridView dataGridLogs;

        private Label lblTcpStatus;
        private Label lblPythonStatus;
        private Label lblPythonError;
        private Label lblLastClient;
        private Label lblLastResult;

        private GroupBox groupImages;
        private PictureBox picTop;
        private PictureBox picSide;
        private Label lblTopImage;
        private Label lblSideImage;

        private Label lblStatsDateTitle;
        private DateTimePicker dtStatsDate;
        private Button btnRefreshStats;

        private Panel panelStatsSummary;
        private Label lblStatsSummaryTotal;
        private Label lblStatsSummaryOk;
        private Label lblStatsSummaryNg;
        private Label lblStatsSummaryRate;

        private Chart chartPie;
        private Chart chartBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // 폼 기본 설정
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Text = "스마트팩토리 모니터 v1";

            // TabControl
            this.tabMain = new TabControl();
            this.tabMonitor = new TabPage();
            this.tabStats = new TabPage();

            this.tabMain.Dock = DockStyle.Fill;
            this.tabMonitor.Text = "실시간 모니터";
            this.tabStats.Text = "생산현황";

            this.tabMain.TabPages.Add(this.tabMonitor);
            this.tabMain.TabPages.Add(this.tabStats);

            this.Controls.Add(this.tabMain);

            // ---------------------------
            // [탭1] 실시간 모니터
            // ---------------------------

            // KPI 컨테이너
            this.panelKPIContainer = new Panel();
            this.panelKPIContainer.Location = new Point(10, 10);
            this.panelKPIContainer.Size = new Size(820, 100);
            this.panelKPIContainer.BorderStyle = BorderStyle.None;

            // KPI 카드: 총 검사
            this.panelTotal = new Panel();
            this.panelTotal.Size = new Size(190, 90);
            this.panelTotal.Location = new Point(0, 0);
            this.panelTotal.BackColor = Color.FromArgb(240, 240, 240); // 연회색
            this.panelTotal.BorderStyle = BorderStyle.FixedSingle;

            this.lblTotalTitle = new Label();
            this.lblTotalTitle.Text = "총 검사";
            this.lblTotalTitle.Font = new Font("맑은 고딕", 10f, FontStyle.Bold);
            this.lblTotalTitle.Location = new Point(10, 10);
            this.lblTotalTitle.AutoSize = true;

            this.lblTotalValue = new Label();
            this.lblTotalValue.Text = "0";
            this.lblTotalValue.Font = new Font("맑은 고딕", 20f, FontStyle.Bold);
            this.lblTotalValue.Location = new Point(10, 35);
            this.lblTotalValue.AutoSize = true;

            this.panelTotal.Controls.Add(this.lblTotalTitle);
            this.panelTotal.Controls.Add(this.lblTotalValue);

            // KPI 카드: 정상
            this.panelOk = new Panel();
            this.panelOk.Size = new Size(190, 90);
            this.panelOk.Location = new Point(200, 0);
            this.panelOk.BackColor = Color.FromArgb(235, 245, 235); // 연초록
            this.panelOk.BorderStyle = BorderStyle.FixedSingle;

            this.lblOkTitle = new Label();
            this.lblOkTitle.Text = "정상";
            this.lblOkTitle.Font = new Font("맑은 고딕", 10f, FontStyle.Bold);
            this.lblOkTitle.Location = new Point(10, 10);
            this.lblOkTitle.AutoSize = true;

            this.lblOkValue = new Label();
            this.lblOkValue.Text = "0";
            this.lblOkValue.Font = new Font("맑은 고딕", 20f, FontStyle.Bold);
            this.lblOkValue.ForeColor = Color.Green;
            this.lblOkValue.Location = new Point(10, 35);
            this.lblOkValue.AutoSize = true;

            this.panelOk.Controls.Add(this.lblOkTitle);
            this.panelOk.Controls.Add(this.lblOkValue);

            // KPI 카드: 불량
            this.panelNg = new Panel();
            this.panelNg.Size = new Size(190, 90);
            this.panelNg.Location = new Point(400, 0);
            this.panelNg.BackColor = Color.FromArgb(245, 235, 235); // 연분홍/연빨
            this.panelNg.BorderStyle = BorderStyle.FixedSingle;

            this.lblNgTitle = new Label();
            this.lblNgTitle.Text = "불량";
            this.lblNgTitle.Font = new Font("맑은 고딕", 10f, FontStyle.Bold);
            this.lblNgTitle.Location = new Point(10, 10);
            this.lblNgTitle.AutoSize = true;

            this.lblNgValue = new Label();
            this.lblNgValue.Text = "0";
            this.lblNgValue.Font = new Font("맑은 고딕", 20f, FontStyle.Bold);
            this.lblNgValue.ForeColor = Color.Red;
            this.lblNgValue.Location = new Point(10, 35);
            this.lblNgValue.AutoSize = true;

            this.panelNg.Controls.Add(this.lblNgTitle);
            this.panelNg.Controls.Add(this.lblNgValue);

            // KPI 카드: 불량률
            this.panelRate = new Panel();
            this.panelRate.Size = new Size(190, 90);
            this.panelRate.Location = new Point(600, 0);
            this.panelRate.BackColor = Color.FromArgb(240, 240, 250); // 회보라
            this.panelRate.BorderStyle = BorderStyle.FixedSingle;

            this.lblRateTitle = new Label();
            this.lblRateTitle.Text = "불량률";
            this.lblRateTitle.Font = new Font("맑은 고딕", 10f, FontStyle.Bold);
            this.lblRateTitle.Location = new Point(10, 10);
            this.lblRateTitle.AutoSize = true;

            this.lblRateValue = new Label();
            this.lblRateValue.Text = "0.0 %";
            this.lblRateValue.Font = new Font("맑은 고딕", 20f, FontStyle.Bold);
            this.lblRateValue.ForeColor = Color.MidnightBlue;
            this.lblRateValue.Location = new Point(10, 35);
            this.lblRateValue.AutoSize = true;

            this.panelRate.Controls.Add(this.lblRateTitle);
            this.panelRate.Controls.Add(this.lblRateValue);

            // KPI 컨테이너에 카드들 넣기
            this.panelKPIContainer.Controls.Add(this.panelTotal);
            this.panelKPIContainer.Controls.Add(this.panelOk);
            this.panelKPIContainer.Controls.Add(this.panelNg);
            this.panelKPIContainer.Controls.Add(this.panelRate);

            // 로그 DataGridView
            this.dataGridLogs = new DataGridView();
            this.dataGridLogs.Location = new Point(10, 120);
            this.dataGridLogs.Size = new Size(820, 400);
            this.dataGridLogs.ReadOnly = true;
            this.dataGridLogs.AllowUserToAddRows = false;
            this.dataGridLogs.AllowUserToDeleteRows = false;
            this.dataGridLogs.AllowUserToResizeRows = false;
            this.dataGridLogs.MultiSelect = false;
            this.dataGridLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridLogs.RowHeadersVisible = false;

            // 상태 라벨 (하단)
            this.lblTcpStatus = new Label();
            this.lblTcpStatus.Text = "TCP: Unknown";
            this.lblTcpStatus.Location = new Point(10, 530);
            this.lblTcpStatus.AutoSize = true;

            this.lblPythonStatus = new Label();
            this.lblPythonStatus.Text = "Python: Unknown";
            this.lblPythonStatus.Location = new Point(10, 555);
            this.lblPythonStatus.AutoSize = true;

            this.lblPythonError = new Label();
            this.lblPythonError.Text = "LastError: None";
            this.lblPythonError.Location = new Point(10, 580);
            this.lblPythonError.AutoSize = true;

            this.lblLastClient = new Label();
            this.lblLastClient.Text = "LastClient: None";
            this.lblLastClient.Location = new Point(10, 605);
            this.lblLastClient.AutoSize = true;

            this.lblLastResult = new Label();
            this.lblLastResult.Text = "LastResult: None";
            this.lblLastResult.Location = new Point(10, 630);
            this.lblLastResult.AutoSize = true;

            // 이미지 그룹박스
            this.groupImages = new GroupBox();
            this.groupImages.Text = "최근 검사 이미지";
            this.groupImages.Font = new Font("맑은 고딕", 9.5f, FontStyle.Bold);
            this.groupImages.Location = new Point(850, 10);
            this.groupImages.Size = new Size(400, 640);

            // TOP 라벨
            this.lblTopImage = new Label();
            this.lblTopImage.Text = "TOP";
            this.lblTopImage.Location = new Point(15, 25);
            this.lblTopImage.AutoSize = true;

            // TOP 이미지 박스
            this.picTop = new PictureBox();
            this.picTop.BorderStyle = BorderStyle.FixedSingle;
            this.picTop.Location = new Point(15, 45);
            this.picTop.Size = new Size(360, 250);
            this.picTop.SizeMode = PictureBoxSizeMode.Zoom;
            this.picTop.BackColor = Color.Black; // ✅ 여백 검정 처리

            // SIDE 라벨
            this.lblSideImage = new Label();
            this.lblSideImage.Text = "SIDE";
            this.lblSideImage.Location = new Point(15, 310);
            this.lblSideImage.AutoSize = true;

            // SIDE 이미지 박스
            this.picSide = new PictureBox();
            this.picSide.BorderStyle = BorderStyle.FixedSingle;
            this.picSide.Location = new Point(15, 330);
            this.picSide.Size = new Size(360, 250);
            this.picSide.SizeMode = PictureBoxSizeMode.Zoom;
            this.picSide.BackColor = Color.Black; // ✅ 여백 검정 처리

            // groupImages에 이미지 관련 컨트롤 추가
            this.groupImages.Controls.Add(this.lblTopImage);
            this.groupImages.Controls.Add(this.picTop);
            this.groupImages.Controls.Add(this.lblSideImage);
            this.groupImages.Controls.Add(this.picSide);

            // 탭1에 컨트롤들 추가
            this.tabMonitor.Controls.Add(this.panelKPIContainer);
            this.tabMonitor.Controls.Add(this.dataGridLogs);
            this.tabMonitor.Controls.Add(this.lblTcpStatus);
            this.tabMonitor.Controls.Add(this.lblPythonStatus);
            this.tabMonitor.Controls.Add(this.lblPythonError);
            this.tabMonitor.Controls.Add(this.lblLastClient);
            this.tabMonitor.Controls.Add(this.lblLastResult);
            this.tabMonitor.Controls.Add(this.groupImages);

            // ---------------------------
            // [탭2] 생산현황
            // ---------------------------

            this.lblStatsDateTitle = new Label();
            this.lblStatsDateTitle.Text = "조회 일자";
            this.lblStatsDateTitle.Location = new Point(20, 20);
            this.lblStatsDateTitle.AutoSize = true;

            this.dtStatsDate = new DateTimePicker();
            this.dtStatsDate.Location = new Point(80, 15);
            this.dtStatsDate.Format = DateTimePickerFormat.Short;
            this.dtStatsDate.Width = 120;

            this.btnRefreshStats = new Button();
            this.btnRefreshStats.Text = "조회";
            this.btnRefreshStats.Location = new Point(210, 13);
            this.btnRefreshStats.Size = new Size(60, 26);

            this.panelStatsSummary = new Panel();
            this.panelStatsSummary.Location = new Point(20, 55);
            this.panelStatsSummary.Size = new Size(250, 200);
            this.panelStatsSummary.BorderStyle = BorderStyle.FixedSingle;
            this.panelStatsSummary.BackColor = Color.WhiteSmoke;

            this.lblStatsSummaryTotal = new Label();
            this.lblStatsSummaryTotal.Text = "총 검사: 0";
            this.lblStatsSummaryTotal.Location = new Point(10, 10);
            this.lblStatsSummaryTotal.AutoSize = true;
            this.lblStatsSummaryTotal.Font = new Font("맑은 고딕", 10f, FontStyle.Bold);

            this.lblStatsSummaryOk = new Label();
            this.lblStatsSummaryOk.Text = "정상: 0";
            this.lblStatsSummaryOk.Location = new Point(10, 50);
            this.lblStatsSummaryOk.AutoSize = true;
            this.lblStatsSummaryOk.ForeColor = Color.Green;

            this.lblStatsSummaryNg = new Label();
            this.lblStatsSummaryNg.Text = "불량: 0";
            this.lblStatsSummaryNg.Location = new Point(10, 80);
            this.lblStatsSummaryNg.AutoSize = true;
            this.lblStatsSummaryNg.ForeColor = Color.Red;

            this.lblStatsSummaryRate = new Label();
            this.lblStatsSummaryRate.Text = "불량률: 0.0 %";
            this.lblStatsSummaryRate.Location = new Point(10, 110);
            this.lblStatsSummaryRate.AutoSize = true;
            this.lblStatsSummaryRate.ForeColor = Color.MidnightBlue;

            this.panelStatsSummary.Controls.Add(this.lblStatsSummaryTotal);
            this.panelStatsSummary.Controls.Add(this.lblStatsSummaryOk);
            this.panelStatsSummary.Controls.Add(this.lblStatsSummaryNg);
            this.panelStatsSummary.Controls.Add(this.lblStatsSummaryRate);

            // 파이차트
            this.chartPie = new Chart();
            this.chartPie.Location = new Point(290, 55);
            this.chartPie.Size = new Size(350, 250);

            ChartArea pieArea = new ChartArea("PieArea");
            this.chartPie.ChartAreas.Add(pieArea);

            Series pieSeries = new Series("PieSeries");
            pieSeries.ChartType = SeriesChartType.Pie;
            pieSeries.ChartArea = "PieArea";
            this.chartPie.Series.Add(pieSeries);

            this.chartPie.Legends.Add(new Legend("PieLegend"));

            // 막대그래프
            this.chartBar = new Chart();
            this.chartBar.Location = new Point(660, 55);
            this.chartBar.Size = new Size(580, 400);

            ChartArea barArea = new ChartArea("BarArea");
            this.chartBar.ChartAreas.Add(barArea);

            Series barSeriesOK = new Series("정상");
            barSeriesOK.ChartType = SeriesChartType.Column;
            barSeriesOK.ChartArea = "BarArea";
            barSeriesOK.Color = Color.FromArgb(100, 0, 128, 0); // 반투명 초록

            Series barSeriesNG = new Series("불량");
            barSeriesNG.ChartType = SeriesChartType.Column;
            barSeriesNG.ChartArea = "BarArea";
            barSeriesNG.Color = Color.FromArgb(100, 255, 0, 0); // 반투명 빨강

            this.chartBar.Series.Add(barSeriesOK);
            this.chartBar.Series.Add(barSeriesNG);

            this.chartBar.Legends.Add(new Legend("BarLegend"));

            // 탭2에 컨트롤 추가
            this.tabStats.Controls.Add(this.lblStatsDateTitle);
            this.tabStats.Controls.Add(this.dtStatsDate);
            this.tabStats.Controls.Add(this.btnRefreshStats);
            this.tabStats.Controls.Add(this.panelStatsSummary);
            this.tabStats.Controls.Add(this.chartPie);
            this.tabStats.Controls.Add(this.chartBar);
        }
        #endregion
    }
}
