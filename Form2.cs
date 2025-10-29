using System;                                           // DateTime 등
using System.Collections.Generic;                       // List<T>
using System.Drawing;                                   // Color, Font
using System.Linq;                                      // LINQ(GroupBy 등)
using System.Windows.Forms;                             // Form, Timer, etc.
using System.IO;                                        // File.Exists
using System.Windows.Forms.DataVisualization.Charting;  // Chart


namespace MFCServer1
{
    public partial class Form2 : Form
    {
        private Timer _timer;            // 1초마다 UI 갱신
        private bool _chartInitDone;     // 차트 초기화 한 번만 할지 체크

        public Form2()
        {
            InitializeComponent();       // 디자이너에서 만든 UI 실제 생성

            // ====== DataGrid 기본 셋업 ======
            SetupDataGrid();

            // ====== 이벤트 연결 ======
            // 로그 행 더블클릭하면 상세 팝업 띄우기
            this.dataGridLogs.CellDoubleClick += DataGridLogs_CellDoubleClick;

            // 생산현황 조회 버튼
            this.btnRefreshStats.Click += BtnRefreshStats_Click;

            // 탭 전환될 때 생산현황 탭 들어오면 차트 갱신
            this.tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;

            // ====== 타이머 생성 ======
            _timer = new Timer();
            _timer.Interval = 1000;      // 1초마다
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        // ------------------------------------------------
        // DataGrid 컬럼 구성 (기존 기능 유지 + 색상 강조 등)
        // ------------------------------------------------
        private void SetupDataGrid()
        {
            // 자동 컬럼 생성 끄고 우리가 수동 생성
            dataGridLogs.AutoGenerateColumns = false;
            dataGridLogs.Columns.Clear();

            // 번호
            var colId = new DataGridViewTextBoxColumn
            {
                HeaderText = "번호",
                DataPropertyName = "Id",       // ServerMonitor.InspectionRecord.Id
                Width = 60,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("맑은 고딕", 9.0f)
                }
            };

            // 시간
            var colTime = new DataGridViewTextBoxColumn
            {
                HeaderText = "시간",
                DataPropertyName = "Time",     // DateTime
                Width = 150,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Format = "yyyy-MM-dd HH:mm:ss",
                    Font = new Font("맑은 고딕", 9.0f)
                }
            };

            // 결과
            var colResult = new DataGridViewTextBoxColumn
            {
                HeaderText = "결과",
                DataPropertyName = "Result",   // "정상"/"비정상"/"에러"
                Width = 70,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("맑은 고딕", 10.0f, FontStyle.Bold),
                    ForeColor = Color.Black
                }
            };

            // 불량 사유
            var colReason = new DataGridViewTextBoxColumn
            {
                HeaderText = "불량 사유",
                DataPropertyName = "Reason",
                Width = 200,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Font = new Font("맑은 고딕", 9.0f)
                }
            };

            // TOP 경로
            var colTopPath = new DataGridViewTextBoxColumn
            {
                HeaderText = "TOP 경로",
                DataPropertyName = "TopPath",
                Width = 200,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Font = new Font("맑은 고딕", 8.5f)
                }
            };

            // SIDE 경로
            var colSidePath = new DataGridViewTextBoxColumn
            {
                HeaderText = "SIDE 경로",
                DataPropertyName = "SidePath",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Font = new Font("맑은 고딕", 8.5f)
                }
            };

            dataGridLogs.Columns.Add(colId);
            dataGridLogs.Columns.Add(colTime);
            dataGridLogs.Columns.Add(colResult);
            dataGridLogs.Columns.Add(colReason);
            dataGridLogs.Columns.Add(colTopPath);
            dataGridLogs.Columns.Add(colSidePath);

            // 결과 색상 강조 ("정상"은 초록, "비정상"/"에러"는 빨강)
            dataGridLogs.CellFormatting += (s, e) =>
            {
                if (dataGridLogs.Columns[e.ColumnIndex].DataPropertyName == "Result" &&
                    e.Value != null)
                {
                    string v = e.Value.ToString();
                    if (v.Contains("비정상") || v.Contains("에러"))
                    {
                        e.CellStyle.ForeColor = Color.Red;
                    }
                    else if (v.Contains("정상"))
                    {
                        e.CellStyle.ForeColor = Color.Green;
                    }
                    e.CellStyle.Font = new Font("맑은 고딕", 10.0f, FontStyle.Bold);
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            };

            // 행 배경도 살짝 칠해주면 가독성↑ (선택적)
            dataGridLogs.RowPrePaint += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dataGridLogs.Rows.Count)
                {
                    var row = dataGridLogs.Rows[e.RowIndex];
                    var rec = row.DataBoundItem as ServerMonitor.InspectionRecord;
                    if (rec != null)
                    {
                        if (rec.Result.Contains("비정상") || rec.Result.Contains("에러"))
                        {
                            row.DefaultCellStyle.BackColor =
                                Color.FromArgb(255, 240, 240); // 연한 빨강톤
                        }
                        else if (rec.Result.Contains("정상"))
                        {
                            row.DefaultCellStyle.BackColor =
                                Color.FromArgb(240, 255, 240); // 연한 초록톤
                        }
                    }
                }
            };
        }

        // ------------------------------------------------
        // 1초마다 호출되는 부분
        //  - ServerMonitor 값 읽어서 라벨 갱신
        //  - 로그 DataGrid 갱신
        //  - 최근 이미지 프리뷰 갱신
        //  - KPI 숫자 갱신
        // ------------------------------------------------
        private void Timer_Tick(object sender, EventArgs e)
        {
            // TCP 상태 업데이트
            if (ServerMonitor.TcpListening)
            {
                lblTcpStatus.Text = "TCP LISTENING : Port " + ServerMonitor.TcpPort;
                lblTcpStatus.ForeColor = Color.LimeGreen;
            }
            else
            {
                lblTcpStatus.Text = "TCP STOPPED";
                lblTcpStatus.ForeColor = Color.Red;
            }

            // 파이썬 AI 상태 업데이트
            if (ServerMonitor.PythonAlive)
            {
                lblPythonStatus.Text = "PYTHON OK";
                lblPythonStatus.ForeColor = Color.LimeGreen;
            }
            else
            {
                lblPythonStatus.Text = "PYTHON DOWN";
                lblPythonStatus.ForeColor = Color.Red;
            }

            // 파이썬 에러 / 최근 클라이언트 / 최근 판정
            lblPythonError.Text = "LastError: " + ServerMonitor.PythonLastError;
            lblLastClient.Text =
                "LastClient: " + ServerMonitor.LastClient +
                " at " +
                (ServerMonitor.LastClientTime == DateTime.MinValue
                    ? "-"
                    : ServerMonitor.LastClientTime.ToString("HH:mm:ss"));
            lblLastResult.Text = "LastResult: " + ServerMonitor.LastResult;

            // 로그 최신순 정렬해서 바인딩
            List<ServerMonitor.InspectionRecord> latestLogs = ServerMonitor
                .GetRecent() // 내부 List 복사본을 가져옴
                .OrderByDescending(x => x.Time)
                .ToList();

            dataGridLogs.DataSource = latestLogs;
            dataGridLogs.Refresh();

            // 최근 이미지 미리보기
            ShowImages(ServerMonitor.LastTopImagePath, ServerMonitor.LastSideImagePath);

            // KPI 카드 갱신
            UpdateKPI(latestLogs);

            // 만약 현재 탭이 생산현황 탭이면 차트도 갱신
            if (tabMain.SelectedTab == tabStats)
            {
                UpdateStatsTabCharts(latestLogs);
            }
        }

        // ------------------------------------------------
        // KPI 카드 숫자 갱신
        // ------------------------------------------------
        private void UpdateKPI(List<ServerMonitor.InspectionRecord> logs)
        {
            // 전체 개수
            int total = logs.Count;

            // 정상 개수
            int okCount = logs.Count(r => r.Result.Contains("정상")
                                        && !r.Result.Contains("비정상")
                                        && !r.Result.Contains("에러"));
            // 위 조건은 "정상" 문자열만 들어있는 경우만 정상으로 카운트하도록 한 것
            // result가 "정상" vs "비정상" vs "에러" 라는 가정 기반

            // 불량 개수 = 전체 - 정상 (에러 포함해서 불량 취급)
            int ngCount = total - okCount;

            double rate = 0.0;
            if (total > 0)
            {
                rate = (double)ngCount * 100.0 / (double)total;
            }

            lblTotalValue.Text = total.ToString();
            lblOkValue.Text = okCount.ToString();
            lblNgValue.Text = ngCount.ToString();
            lblRateValue.Text = rate.ToString("0.0") + " %";
        }

        // ------------------------------------------------
        // 이미지 프리뷰 (기존 기능 유지)
        // ------------------------------------------------
        private void ShowImages(string topPath, string sidePath)
        {
            if (!string.IsNullOrEmpty(topPath) && File.Exists(topPath))
            {
                try
                {
                    picTop.Image = LoadImageNoLock(topPath);
                }
                catch { /* 이미지 로딩 실패는 무시 */ }
            }

            if (!string.IsNullOrEmpty(sidePath) && File.Exists(sidePath))
            {
                try
                {
                    picSide.Image = LoadImageNoLock(sidePath);
                }
                catch { }
            }
        }

        // 파일 잠금없이 이미지 읽기
        private Image LoadImageNoLock(string path)
        {
            using (var fs = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite))
            {
                var ms = new System.IO.MemoryStream();
                fs.CopyTo(ms);
                ms.Position = 0;
                return Image.FromStream(ms);
            }
        }

        // ------------------------------------------------
        // 로그 더블클릭 시 상세 팝업 띄우기
        // ------------------------------------------------
        private void DataGridLogs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 유효한 행인지 확인
            if (e.RowIndex < 0 || e.RowIndex >= dataGridLogs.Rows.Count)
                return;

            var rec = dataGridLogs.Rows[e.RowIndex].DataBoundItem
                        as ServerMonitor.InspectionRecord;
            if (rec == null) return;

            // 상세 팝업 띄우기
            using (var dlg = new InspectionDetailForm(rec))
            {
                dlg.StartPosition = FormStartPosition.CenterParent; // 가운데
                dlg.ShowDialog(this); // 모달로
            }
        }

        // ------------------------------------------------
        // 탭 바꼈을 때 (생산현황 탭 들어갈 때 차트 갱신)
        // ------------------------------------------------
        private void TabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabStats)
            {
                // 필요 시 한번 초기화 (축 스타일 같은거)
                if (!_chartInitDone)
                {
                    InitStatsCharts();
                    _chartInitDone = true;
                }

                // 현재 로그 데이터로 차트 그리기
                var logs = ServerMonitor.GetRecent().ToList();
                UpdateStatsTabCharts(logs);
            }
        }

        // ------------------------------------------------
        // "조회" 버튼 눌렀을 때
        //  - 여기서는 아직 DB쿼리 없이 메모리에서만 집계
        //  - 나중에 DB에서 dtStatsDate.Value 날짜 기준으로 SELECT하면 됨
        // ------------------------------------------------
        private void BtnRefreshStats_Click(object sender, EventArgs e)
        {
            var logs = ServerMonitor.GetRecent().ToList();
            UpdateStatsTabCharts(logs);
        }

        // ------------------------------------------------
        // 생산현황 탭 차트 초기 스타일 설정
        // ------------------------------------------------
        private void InitStatsCharts()
        {
            // 파이차트 범례 위치/폰트 같은 것도 꾸밀 수 있음
            chartPie.Series["PieSeries"]["PieLabelStyle"] = "Outside"; // 파이 밖에 라벨
            chartPie.Series["PieSeries"].IsValueShownAsLabel = true;   // 값 표시

            // 막대그래프 축 스타일
            chartBar.ChartAreas["BarArea"].AxisX.Title = "시간대(시)";
            chartBar.ChartAreas["BarArea"].AxisY.Title = "검사 개수";
            chartBar.ChartAreas["BarArea"].AxisX.Interval = 1; // 한시간 단위 등
        }

        // 생산현황 탭 데이터 갱신
        // - allLogs: ServerMonitor.GetRecent() 등에서 온 전체 기록 리스트
        // - dtStatsDate.Value 날짜 기준으로 하루치만 뽑아서 차트/요약 패널 업데이트
        private void UpdateStatsTabCharts(List<ServerMonitor.InspectionRecord> allLogs)
        {
            // 1) 날짜 필터
            //    생산현황 탭은 특정 날짜별 통계를 보고싶은 거라
            //    DateTimePicker(dtStatsDate)에 설정된 날짜만 사용한다.
            DateTime targetDay = dtStatsDate.Value.Date;

            var dayLogs = allLogs
                .Where(r => r.Time.Date == targetDay)
                .ToList();

            // 2) 정상 / 불량 개수 집계
            //    기준:
            //    - Result가 "정상"만 포함하고 "비정상" / "에러" 안들어간 경우 => 정상
            //    - 나머지 전부 불량 취급
            int total = dayLogs.Count;

            int okCount = dayLogs.Count(r =>
                r.Result.Contains("정상") &&
                !r.Result.Contains("비정상") &&
                !r.Result.Contains("에러")
            );

            int ngCount = total - okCount; // 나머지 전부 불량 처리

            double rate = 0.0;
            if (total > 0)
                rate = (double)ngCount * 100.0 / (double)total;

            // 3) 좌측 요약 패널 라벨 텍스트 갱신
            //    (panelStatsSummary 안의 라벨 4개)
            lblStatsSummaryTotal.Text = $"총 검사: {total}";
            lblStatsSummaryOk.Text = $"정상: {okCount}";
            lblStatsSummaryNg.Text = $"불량: {ngCount}";
            lblStatsSummaryRate.Text = $"불량률: {rate:0.0} %";

            // 4) 파이차트 (정상 vs 불량 비율)
            //
            // chartPie 안에는 PieSeries 라는 이름의 Series가 있다고 가정하고 설정했다.
            // SeriesChartType.Pie 로 설정돼 있어야 하고,
            // AddY() 는 '데이터포인트를 추가하고 그 포인트의 인덱스(int)를 리턴'한다.
            // 따라서 index를 받아서 pieSeries.Points[index]로 꾸며줘야 한다.
            var pieSeries = chartPie.Series["PieSeries"];
            pieSeries.Points.Clear(); // 기존 포인트 비우고 다시 그림

            // 정상 조각
            int idxOk = pieSeries.Points.AddY(okCount); // 인덱스 반환
            pieSeries.Points[idxOk].LegendText = "정상";                  // 범례에 표시될 이름
            pieSeries.Points[idxOk].Label = $"정상 {okCount}";            // 조각 위/옆 라벨
            pieSeries.Points[idxOk].Color = System.Drawing.Color.FromArgb(0, 128, 0); // 초록

            // 불량 조각
            int idxNg = pieSeries.Points.AddY(ngCount);
            pieSeries.Points[idxNg].LegendText = "불량";
            pieSeries.Points[idxNg].Label = $"불량 {ngCount}";
            pieSeries.Points[idxNg].Color = System.Drawing.Color.Red;    // 빨강

            // 5) 막대그래프 (시간대별 생산량)
            //
            // chartBar 안에는 "정상", "불량" 이라는 이름의 Series 2개가 있다고 가정했다.
            // 시간대별(예: 09시,10시...)로 그룹핑해서 각각 정상/불량 갯수를 막대로 표시.
            //
            // step:
            //   - hour별 group
            //   - 각 hour마다 정상 개수 / 불량 개수 계산
            //   - seriesOK / seriesNG 에 AddXY 로 포인트를 넣는다.
            //   - AddXY 또한 인덱스를 리턴하므로, 그 인덱스 이용해 ToolTip 설정한다.
            var grouped = dayLogs
                .GroupBy(r => r.Time.Hour)  // 같은 시(hour)끼리 묶음
                .OrderBy(g => g.Key)        // 시간 오름차순
                .Select(g => new
                {
                    Hour = g.Key, // 예: 9, 10, 11 ...
                    Ok = g.Count(x =>
                        x.Result.Contains("정상") &&
                        !x.Result.Contains("비정상") &&
                        !x.Result.Contains("에러")
                    ),
                    Ng = g.Count(x =>
                        !(x.Result.Contains("정상") &&
                          !x.Result.Contains("비정상") &&
                          !x.Result.Contains("에러"))
                    )
                })
                .ToList();

            var seriesOK = chartBar.Series["정상"];
            var seriesNG = chartBar.Series["불량"];

            seriesOK.Points.Clear();
            seriesNG.Points.Clear();

            foreach (var item in grouped)
            {
                // 예: "09시", "10시"
                string hourLabel = item.Hour.ToString("D2") + "시";

                // 정상 막대
                int pointIndexOk = seriesOK.Points.AddXY(hourLabel, item.Ok);
                seriesOK.Points[pointIndexOk].ToolTip = $"정상 {item.Ok}";

                // 불량 막대
                int pointIndexNg = seriesNG.Points.AddXY(hourLabel, item.Ng);
                seriesNG.Points[pointIndexNg].ToolTip = $"불량 {item.Ng}";
            }
        }
    }
}

