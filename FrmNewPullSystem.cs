using System.Data;
using System.Data.SqlClient;

namespace PullSystemApp
{
    public partial class FrmNewPullSystem : Form
    {
        private string connectionString = "";

        public FrmNewPullSystem()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object? sender, EventArgs e)
        {
            connectionString = txtConnectionString.Text.Trim();
            if (string.IsNullOrEmpty(connectionString))
            {
                MessageBox.Show("Please enter a connection string.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                }
                statusLabel.Text = "Connected successfully.";
                MessageBox.Show("Connection successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Connection failed.";
                MessageBox.Show("Connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GetDataTable(string query)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        private void ExecuteNonQuery(string query)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private string? ExecuteScalarString(string query)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    var result = cmd.ExecuteScalar();
                    return result?.ToString();
                }
            }
        }

        private DataTable ExecuteReaderToTable(string query)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        private void LoadGrid1Data()
        {
            string query;
            if (!string.IsNullOrEmpty(txtPoNo.Text))
            {
                query = "select * from WipFirstInLastOutDetails where pono like'%" + txtPoNo.Text + "%' and WoMovingStation!='' and WoInTime!='1900-01-01 00:00:00.000' order by wono";
            }
            else
            {
                query = "select * from WipFirstInLastOutDetails where pono ='" + txtPoNo.Text + "' and WoMovingStation!='' and WoInTime!='1900-01-01 00:00:00.000' order by wono";
            }
            dgvGrid1.DataSource = GetDataTable(query);
        }

        private void LoadGrid2Data(string woNo)
        {
            string query = "select * from pullsystemdetails where WoNo='" + woNo + "' order by In_Date";
            dgvGrid2.DataSource = GetDataTable(query);
        }

        private void dgvGrid1_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvGrid1.SelectedRows.Count > 0)
            {
                var row = dgvGrid1.SelectedRows[0];
                if (row.Cells["WoNo"] != null && row.Cells["WoNo"].Value != null)
                {
                    string woNo = row.Cells["WoNo"].Value.ToString() ?? "";
                    LoadGrid2Data(woNo);
                }
            }
        }

        private void PopulateWipDetails(string poNoFilter)
        {
            ExecuteNonQuery("truncate table WipFirstInLastOutDetails");
            ExecuteNonQuery("truncate table PullSystemDetails");

            string qryOrders = "select * from Qry_Order where Cust_PO like '%" + poNoFilter + "%' and Cust_PO NOT LIKE '%[_]%' AND ( Cust_PO NOT LIKE '%-%' OR ( Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B34%' OR (Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B35%') OR (Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B36%') ) )";

            var dtOrders = GetDataTable(qryOrders);
            foreach (DataRow orderRow in dtOrders.Rows)
            {
                string MoNo = orderRow["Ur_MO_no"].ToString() ?? "";
                string PoNo = orderRow["Cust_PO"].ToString() ?? "";
                string PartNo = orderRow["Partno"].ToString() ?? "";
                string status = orderRow["UR_Order_Status"].ToString() ?? "";

                var dtRouting = GetDataTable("Select * from Released_RoutingDetails where routingsheet_mo='" + MoNo + "' order by WorkOrderNo");
                foreach (DataRow routeRow in dtRouting.Rows)
                {
                    string Station = routeRow["RoutingSheet_Operation"].ToString() ?? "";
                    string WoNo = routeRow["WorkOrderNo"].ToString() ?? "";

                    var dtCheck = GetDataTable("Select * from WipFirstInLastOutDetails where wono='" + WoNo + "'");
                    if (dtCheck.Rows.Count > 0) continue;

                    string WoInTime = "1/1/1900";
                    string WoMovingStation = "";
                    string WoOutTime = "1/1/1900";
                    string teamcode = "";
                    bool Shift = false;

                    // Get In Time
                    var dtIn = GetDataTable("select top 1 * from WIP_MovementLog_Live where wo_no = '" + WoNo + "' and WO_Status='I' order by WO_Time asc");
                    if (dtIn.Rows.Count > 0)
                    {
                        WoInTime = dtIn.Rows[0]["WO_Time"].ToString() ?? "1/1/1900";
                        WoMovingStation = dtIn.Rows[0]["WO_MovingStation"].ToString() ?? "";
                    }
                    else
                    {
                        var dtInArchive = GetDataTable("select top 1 * from WIP_MovementLog where wo_no = '" + WoNo + "' and WO_Status='I' order by WO_Time asc");
                        if (dtInArchive.Rows.Count > 0)
                        {
                            WoInTime = dtInArchive.Rows[0]["WO_Time"].ToString() ?? "1/1/1900";
                            WoMovingStation = dtInArchive.Rows[0]["WO_MovingStation"].ToString() ?? "";
                        }
                    }

                    // Get Out Time
                    var dtOut = GetDataTable("select top 1 * from WIP_MovementLog_Live where wo_no = '" + WoNo + "' and WO_Status='O' order by WO_Time desc");
                    if (dtOut.Rows.Count > 0)
                    {
                        WoOutTime = dtOut.Rows[0]["WO_Time"].ToString() ?? "1/1/1900";
                        WoMovingStation = dtOut.Rows[0]["WO_MovingStation"].ToString() ?? "";
                    }
                    else
                    {
                        var dtOutArchive = GetDataTable("select top 1 * from WIP_MovementLog where wo_no = '" + WoNo + "' and WO_Status='O' order by WO_Time desc");
                        if (dtOutArchive.Rows.Count > 0)
                        {
                            WoOutTime = dtOutArchive.Rows[0]["WO_Time"].ToString() ?? "1/1/1900";
                            WoMovingStation = dtOutArchive.Rows[0]["WO_MovingStation"].ToString() ?? "";
                        }
                    }

                    // Get Team Code
                    var dtTeam = GetDataTable("select top 1 WO_LineNo from WIP_MasterDetails_Live where WO_No='" + WoNo + "'");
                    if (dtTeam.Rows.Count > 0)
                    {
                        teamcode = dtTeam.Rows[0]["WO_LineNo"].ToString() ?? "";
                    }
                    else
                    {
                        var dtTeamArchive = GetDataTable("select top 1 WO_LineNo from WIP_MasterDetails where WO_No='" + WoNo + "'");
                        if (dtTeamArchive.Rows.Count > 0)
                        {
                            teamcode = dtTeamArchive.Rows[0]["WO_LineNo"].ToString() ?? "";
                        }
                    }

                    // Check 24-hour shift
                    var dtShift = GetDataTable("select * from ConfigTable24hours where TeamCode='" + teamcode + "'");
                    Shift = dtShift.Rows.Count > 0;

                    // Insert record
                    string insertQuery = "insert into WipFirstInLastOutDetails(PoNo,MoNo,Station,PartNo,WoNo,WoInTime,WoMovingStation,WoOutTime,TeamCode,Wo_Status,Shift)values('" +
                        PoNo + "','" + MoNo + "','" + Station + "','" + PartNo + "','" + WoNo + "','" + WoInTime + "','" + WoMovingStation + "','" + WoOutTime + "','" + teamcode + "','" + status + "','" + Shift + "')";
                    ExecuteNonQuery(insertQuery);
                }
            }
        }

        private void ProcessPullSystemDetails(string poNoText)
        {
            ExecuteNonQuery("truncate table PullSystemDetails");

            TimeSpan endtime = TimeSpan.Parse("16:00");
            TimeSpan Iendtime = TimeSpan.Parse("16:00");
            TimeSpan Oendtime = TimeSpan.Parse("16:00");
            TimeSpan IBetweenDays = TimeSpan.Parse("07:30");
            TimeSpan OBetweenDays = TimeSpan.Parse("16:00");
            TimeSpan ProcessMinutes = TimeSpan.Parse("00:00");

            var dtWip = GetDataTable("select * from WipFirstInLastOutDetails where PoNo like'%" + poNoText + "%' and WoMovingStation!='' and WoInTime!='1900-01-01 00:00:00.000' order by wono");

            foreach (DataRow row in dtWip.Rows)
            {
                string WoNo = row["WoNo"].ToString() ?? "";
                DateTime InDate = DateTime.Parse(DateTime.Parse(row["WoInTime"].ToString()!).ToString("yyyy-MM-dd"));
                TimeSpan InTime = TimeSpan.Parse(DateTime.Parse(row["WoInTime"].ToString()!).ToString("HH:mm:ss"));
                DateTime OutDate = DateTime.Parse(DateTime.Parse(row["WoOutTime"].ToString()!).ToString("yyyy-MM-dd"));
                TimeSpan OutTime = TimeSpan.Parse(DateTime.Parse(row["WoOutTime"].ToString()!).ToString("HH:mm:ss"));
                bool shift = bool.Parse(row["Shift"].ToString()!);

                if (InTime < endtime) Iendtime = TimeSpan.Parse("16:00");
                if (InTime > endtime) Iendtime = TimeSpan.Parse("18:00");
                if (OutTime < endtime) Oendtime = TimeSpan.Parse("16:00");
                if (OutTime > endtime) Oendtime = TimeSpan.Parse("18:00");

                if (shift)
                {
                    Iendtime = TimeSpan.Parse("23:59");
                    IBetweenDays = TimeSpan.Parse("00:01");
                    OBetweenDays = TimeSpan.Parse("23:59");
                }
                else
                {
                    IBetweenDays = TimeSpan.Parse("07:30");
                    OBetweenDays = TimeSpan.Parse("16:00");
                }

                if (InDate == OutDate)
                {
                    double TotalMinute = 0;
                    ProcessMinutes = OutTime - InTime;
                    TotalMinute = ProcessMinutes.TotalMinutes;
                    if (ProcessMinutes.TotalMinutes >= 510) TotalMinute = ProcessMinutes.TotalMinutes - 30;

                    ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                        poNoText + "','" + WoNo + "','" + InDate + "','" + InTime + "','" + OutDate + "','" + OutTime + "'," + TotalMinute + ")");
                }
                else
                {
                    double TotalMinute = 0;
                    ProcessMinutes = Iendtime - InTime;
                    TotalMinute = ProcessMinutes.TotalMinutes;
                    if (ProcessMinutes.TotalMinutes >= 510) TotalMinute = ProcessMinutes.TotalMinutes - 30;

                    ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                        poNoText + "','" + WoNo + "','" + InDate + "','" + InTime + "','" + InDate + "','" + Iendtime + "'," + TotalMinute + ")");

                    if (InDate < OutDate)
                    {
                        var AddDays = InDate;
                        for (var i = 1; AddDays < OutDate; i++)
                        {
                            TotalMinute = 0;
                            ProcessMinutes = OBetweenDays - IBetweenDays;
                            TotalMinute = ProcessMinutes.TotalMinutes;
                            if (ProcessMinutes.TotalMinutes >= 510) TotalMinute = ProcessMinutes.TotalMinutes - 30;

                            AddDays = AddDays.AddDays(1);
                            string[] leavedate = AddDays.ToString().Split(' ');
                            var chkifsunday = AddDays.DayOfWeek.ToString().ToUpper();

                            if (chkifsunday == "SUNDAY")
                            {
                                Iendtime = TimeSpan.Parse("23:59");
                                IBetweenDays = TimeSpan.Parse("00:01");
                                OBetweenDays = TimeSpan.Parse("06:00");
                                TotalMinute = 0;
                                ProcessMinutes = OBetweenDays - IBetweenDays;
                                TotalMinute = ProcessMinutes.TotalMinutes;
                                if (ProcessMinutes.TotalMinutes >= 510) TotalMinute = ProcessMinutes.TotalMinutes - 30;
                            }
                            else
                            {
                                if (InTime < endtime) Iendtime = TimeSpan.Parse("16:00");
                                if (InTime > endtime) Iendtime = TimeSpan.Parse("18:00");
                                if (OutTime < endtime) Oendtime = TimeSpan.Parse("16:00");
                                if (OutTime > endtime) Oendtime = TimeSpan.Parse("18:00");

                                if (shift)
                                {
                                    Iendtime = TimeSpan.Parse("23:59");
                                    IBetweenDays = TimeSpan.Parse("00:01");
                                    OBetweenDays = TimeSpan.Parse("23:59");
                                }
                                else
                                {
                                    IBetweenDays = TimeSpan.Parse("07:30");
                                    OBetweenDays = TimeSpan.Parse("16:00");
                                }
                            }

                            // Check factory leave
                            var dtLeave = GetDataTable("select * from Factory_leaves where Leave_date='" + leavedate[0] + "'");
                            if (dtLeave.Rows.Count == 0)
                            {
                                bool compensDate = false;
                                var dtComp = GetDataTable("select * from Factory_leaves where exec_comp_date='" + leavedate[0] + "'");
                                if (dtComp.Rows.Count > 0)
                                {
                                    compensDate = true;
                                    Iendtime = TimeSpan.Parse("23:59");
                                    IBetweenDays = TimeSpan.Parse("00:01");
                                    OBetweenDays = TimeSpan.Parse("06:00");
                                    TotalMinute = 0;
                                    ProcessMinutes = OBetweenDays - IBetweenDays;
                                    TotalMinute = ProcessMinutes.TotalMinutes;
                                    if (ProcessMinutes.TotalMinutes >= 510) TotalMinute = ProcessMinutes.TotalMinutes - 30;
                                }

                                if (chkifsunday != "SUNDAY" || compensDate)
                                {
                                    TotalMinute = 0;
                                    ProcessMinutes = OBetweenDays - IBetweenDays;
                                    TotalMinute = ProcessMinutes.TotalMinutes;
                                    if (ProcessMinutes.TotalMinutes >= 510) TotalMinute = ProcessMinutes.TotalMinutes - 30;

                                    if (AddDays != OutDate)
                                    {
                                        ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                                            poNoText + "','" + WoNo + "','" + AddDays + "','" + IBetweenDays + "','" + AddDays + "','" + OBetweenDays + "'," + TotalMinute + ")");
                                    }
                                }
                            }
                            else
                            {
                                if (shift)
                                {
                                    var previousday = AddDays.AddDays(-1);
                                    var dtPrevLeave = GetDataTable("select * from Factory_leaves where Leave_date='" + previousday + "'");
                                    if (dtPrevLeave.Rows.Count == 0)
                                    {
                                        if (AddDays == DateTime.Parse(leavedate[0]))
                                        {
                                            Iendtime = TimeSpan.Parse("23:59");
                                            IBetweenDays = TimeSpan.Parse("00:01");
                                            OBetweenDays = TimeSpan.Parse("06:00");
                                            TotalMinute = 0;
                                            ProcessMinutes = OBetweenDays - IBetweenDays;
                                            TotalMinute = ProcessMinutes.TotalMinutes;
                                            if (ProcessMinutes.TotalMinutes >= 510) TotalMinute = ProcessMinutes.TotalMinutes - 30;
                                        }
                                        if (AddDays != OutDate)
                                        {
                                            ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                                                poNoText + "','" + WoNo + "','" + AddDays + "','" + IBetweenDays + "','" + AddDays + "','" + OBetweenDays + "'," + TotalMinute + ")");
                                        }
                                    }
                                }
                            }
                        }
                    }

                    // Final out-date record
                    ProcessMinutes = OutTime - IBetweenDays;
                    double finalMinute = ProcessMinutes.TotalMinutes;
                    if (ProcessMinutes.TotalMinutes >= 510) finalMinute = ProcessMinutes.TotalMinutes - 30;

                    ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                        poNoText + "','" + WoNo + "','" + OutDate + "','" + IBetweenDays + "','" + OutDate + "','" + OutTime + "'," + finalMinute + ")");
                }
            }
        }

        private void UpdateProcessDays()
        {
            var dtSummary = GetDataTable("SELECT WoNo,SUM(ProcessMinutes) AS TotalProcessMinutes FROM pullsystemdetails GROUP BY PONO,WoNo");
            foreach (DataRow row in dtSummary.Rows)
            {
                string wono = row["WoNo"].ToString() ?? "";
                bool isEightHourDay = false;

                var dtShift = GetDataTable("select Shift from WipFirstInLastOutDetails where WoNo='" + wono + "'");
                if (dtShift.Rows.Count > 0)
                {
                    isEightHourDay = bool.Parse(dtShift.Rows[dtShift.Rows.Count - 1]["Shift"].ToString()!);
                }

                int totalMinutes = Convert.ToInt32(row["TotalProcessMinutes"]);
                int hoursPerDay = isEightHourDay ? 24 : 8;
                int minutesPerDay = hoursPerDay * 60;
                int days = totalMinutes / minutesPerDay;
                int remainingMinutes = totalMinutes % minutesPerDay;
                int hours = remainingMinutes / 60;
                int minutes = remainingMinutes % 60;

                string processTime = days + " day, " + hours + " hour, " + minutes + " minutes";
                ExecuteNonQuery("update WipFirstInLastOutDetails set ProcessDays='" + processTime + "' where wono='" + wono + "'");
            }
        }

        private void CalculateTotalProcessTime()
        {
            if (string.IsNullOrEmpty(txtPoNo.Text)) return;

            DateTime FirstStationInDate = DateTime.Now;
            DateTime LastStationOutDate = DateTime.Now;
            TimeSpan FirstStationInTimeCutOff = TimeSpan.Parse("23:59");
            TimeSpan FirstStationInTime = TimeSpan.Parse("23:59");
            TimeSpan LastStationInTimeCutOff = TimeSpan.Parse("06:00");
            TimeSpan LastStationOutTime = TimeSpan.Parse("06:00");

            var dtFirst = GetDataTable("select top 1 *,CONCAT(In_Date ,' ', In_Time) as INDateTime from pullsystemdetails order by INDateTime");
            if (dtFirst.Rows.Count > 0)
            {
                FirstStationInTime = TimeSpan.Parse(dtFirst.Rows[0]["In_Time"].ToString()!);
                FirstStationInDate = DateTime.Parse(dtFirst.Rows[0]["In_Date"].ToString()!);
            }
            TimeSpan InDateTotalProcessMinutes = FirstStationInTimeCutOff - FirstStationInTime;

            var dtLast = GetDataTable("select top 1 *,CONCAT(Out_Date , ' ',Out_Time) as OutDateTime from pullsystemdetails order by OutDateTime desc");
            if (dtLast.Rows.Count > 0)
            {
                LastStationOutTime = TimeSpan.Parse(dtLast.Rows[0]["Out_Time"].ToString()!);
                LastStationOutDate = DateTime.Parse(dtLast.Rows[0]["Out_Date"].ToString()!);
            }
            TimeSpan OutDateTotalProcessMinutes = LastStationOutTime - LastStationInTimeCutOff;

            if (FirstStationInDate == LastStationOutDate)
            {
                TimeSpan total = LastStationOutTime - FirstStationInTime;
                int totalMinutes = Convert.ToInt32(total.TotalMinutes);
                int hoursPerDay = 8;
                int minutesPerDay = hoursPerDay * 60;
                int days = totalMinutes / minutesPerDay;
                int remainingMinutes = totalMinutes % minutesPerDay;
                int hours = remainingMinutes / 60;
                int minutes = remainingMinutes % 60;
                txtTotalProcessingTime.Text = days + " day, " + hours + " hour, " + minutes + " minutes";
            }
            else
            {
                var startdate = FirstStationInDate.AddDays(1);
                int count = 0;
                for (int i = 0; startdate < LastStationOutDate; i++)
                {
                    startdate = startdate.AddDays(1);
                    count++;
                }

                TimeSpan total = InDateTotalProcessMinutes + OutDateTotalProcessMinutes;
                int totalMinutes = Convert.ToInt32(total.TotalMinutes);
                int hoursPerDay = 8;
                int minutesPerDay = hoursPerDay * 60;
                int days = totalMinutes / minutesPerDay;
                int remainingMinutes = totalMinutes % minutesPerDay;
                int hours = remainingMinutes / 60;
                int minutes = remainingMinutes % 60;

                int factoryleave = 0;
                var sundays = GetSundaysBetween(FirstStationInDate, LastStationOutDate);

                var dtLeaves = GetDataTable("select Leave_date from Factory_leaves where Leave_date between '" + FirstStationInDate + "' and '" + LastStationOutDate + "'");
                factoryleave = dtLeaves.Rows.Count;

                string processTime = (days + count) - (sundays.Count + factoryleave) + " day, " + hours + " hour, " + minutes + " minutes";
                txtTotalProcessingTime.Text = processTime;
            }
        }

        private void btnProcess_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                MessageBox.Show("Please connect to the database first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(txtPoNo.Text))
            {
                MessageBox.Show("Please enter a PO Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                statusLabel.Text = "Processing...";
                Cursor = Cursors.WaitCursor;
                Application.DoEvents();

                PopulateWipDetails(txtPoNo.Text);
                ProcessPullSystemDetails(txtPoNo.Text);
                UpdateProcessDays();
                CalculateTotalProcessTime();
                LoadGrid1Data();

                statusLabel.Text = "Process completed.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Error occurred.";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnAllPO_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                MessageBox.Show("Please connect to the database first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                statusLabel.Text = "Processing All POs...";
                Cursor = Cursors.WaitCursor;
                Application.DoEvents();

                // Get the list of POs
                string qry1;
                if (!string.IsNullOrEmpty(txtPoNo.Text))
                {
                    qry1 = "select * from Qry_Order where Cust_PO like '%" + txtPoNo.Text + "%' and Cust_PO NOT LIKE '%[_]%' AND ( Cust_PO NOT LIKE '%-%' OR ( Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B34%' OR (Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B35%') OR (Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B36%') ) )";
                }
                else
                {
                    qry1 = "select distinct Cust_PO from orders where Order_status ='C' and cust_po not like '%-%' and cust_po not like '%[_]%' and Cust_PO not in (select pono from PullSystemDetails)";
                }

                var dtPOs = GetDataTable(qry1);
                foreach (DataRow poRow in dtPOs.Rows)
                {
                    string custPO = "";
                    if (dtPOs.Columns.Contains("Cust_PO"))
                        custPO = poRow["Cust_PO"].ToString() ?? "";
                    else if (dtPOs.Columns.Contains("cust_po"))
                        custPO = poRow["cust_po"].ToString() ?? "";

                    if (string.IsNullOrEmpty(custPO)) continue;

                    // Populate WIP details for each PO
                    var dtOrders = GetDataTable("select * from Qry_Order where Cust_PO like '%" + custPO + "%' and Cust_PO NOT LIKE '%[_]%' AND ( Cust_PO NOT LIKE '%-%' OR ( Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B34%' OR (Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B35%') OR (Cust_PO LIKE '%-%' AND UPPER(PartNo) LIKE 'B36%') ) )");

                    foreach (DataRow orderRow in dtOrders.Rows)
                    {
                        string MoNo = orderRow["Ur_MO_no"].ToString() ?? "";
                        string PoNo = orderRow["Cust_PO"].ToString() ?? "";
                        string PartNo = orderRow["Partno"].ToString() ?? "";
                        string status = orderRow["UR_Order_Status"].ToString() ?? "";

                        var dtRouting = GetDataTable("Select * from Released_RoutingDetails where routingsheet_mo='" + MoNo + "' order by WorkOrderNo");
                        foreach (DataRow routeRow in dtRouting.Rows)
                        {
                            string Station = routeRow["RoutingSheet_Operation"].ToString() ?? "";
                            string WoNo = routeRow["WorkOrderNo"].ToString() ?? "";

                            var dtCheck = GetDataTable("Select * from WipFirstInLastOutDetails where wono='" + WoNo + "'");
                            if (dtCheck.Rows.Count > 0) continue;

                            string WoInTime = "1/1/1900";
                            string WoMovingStation = "";
                            string WoOutTime = "1/1/1900";
                            string teamcode = "";
                            bool Shift = false;

                            var dtIn = GetDataTable("select top 1 * from WIP_MovementLog_Live where wo_no = '" + WoNo + "' and WO_Status='I' order by WO_Time asc");
                            if (dtIn.Rows.Count > 0)
                            {
                                WoInTime = dtIn.Rows[0]["WO_Time"].ToString() ?? "1/1/1900";
                                WoMovingStation = dtIn.Rows[0]["WO_MovingStation"].ToString() ?? "";
                            }
                            else
                            {
                                var dtInArch = GetDataTable("select top 1 * from WIP_MovementLog where wo_no = '" + WoNo + "' and WO_Status='I' order by WO_Time asc");
                                if (dtInArch.Rows.Count > 0)
                                {
                                    WoInTime = dtInArch.Rows[0]["WO_Time"].ToString() ?? "1/1/1900";
                                    WoMovingStation = dtInArch.Rows[0]["WO_MovingStation"].ToString() ?? "";
                                }
                            }

                            var dtOut = GetDataTable("select top 1 * from WIP_MovementLog_Live where wo_no = '" + WoNo + "' and WO_Status='O' order by WO_Time desc");
                            if (dtOut.Rows.Count > 0)
                            {
                                WoOutTime = dtOut.Rows[0]["WO_Time"].ToString() ?? "1/1/1900";
                                WoMovingStation = dtOut.Rows[0]["WO_MovingStation"].ToString() ?? "";
                            }
                            else
                            {
                                var dtOutArch = GetDataTable("select top 1 * from WIP_MovementLog where wo_no = '" + WoNo + "' and WO_Status='O' order by WO_Time desc");
                                if (dtOutArch.Rows.Count > 0)
                                {
                                    WoOutTime = dtOutArch.Rows[0]["WO_Time"].ToString() ?? "1/1/1900";
                                    WoMovingStation = dtOutArch.Rows[0]["WO_MovingStation"].ToString() ?? "";
                                }
                            }

                            var dtTeam = GetDataTable("select top 1 WO_LineNo from WIP_MasterDetails_Live where WO_No='" + WoNo + "'");
                            if (dtTeam.Rows.Count > 0)
                            {
                                teamcode = dtTeam.Rows[0]["WO_LineNo"].ToString() ?? "";
                            }
                            else
                            {
                                var dtTeamArch = GetDataTable("select top 1 WO_LineNo from WIP_MasterDetails where WO_No='" + WoNo + "'");
                                if (dtTeamArch.Rows.Count > 0)
                                    teamcode = dtTeamArch.Rows[0]["WO_LineNo"].ToString() ?? "";
                            }

                            var dtShiftCheck = GetDataTable("select * from ConfigTable24hours where TeamCode='" + teamcode + "'");
                            Shift = dtShiftCheck.Rows.Count > 0;

                            ExecuteNonQuery("insert into WipFirstInLastOutDetails(PoNo,MoNo,Station,PartNo,WoNo,WoInTime,WoMovingStation,WoOutTime,TeamCode,Wo_Status,Shift)values('" +
                                PoNo + "','" + MoNo + "','" + Station + "','" + PartNo + "','" + WoNo + "','" + WoInTime + "','" + WoMovingStation + "','" + WoOutTime + "','" + teamcode + "','" + status + "','" + Shift + "')");
                        }
                    }
                }

                // Process pull system details for all WIP records
                ProcessAllPOPullSystemDetails();
                UpdateProcessDays();
                CalculateTotalProcessTime();
                LoadGrid1Data();

                statusLabel.Text = "All PO processing completed.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Error occurred.";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ProcessAllPOPullSystemDetails()
        {
            TimeSpan endtime = TimeSpan.Parse("16:00");
            TimeSpan Iendtime = TimeSpan.Parse("16:00");
            TimeSpan Oendtime = TimeSpan.Parse("16:00");
            TimeSpan IBetweenDays = TimeSpan.Parse("07:30");
            TimeSpan OBetweenDays = TimeSpan.Parse("16:00");
            TimeSpan ProcessMinutes = TimeSpan.Parse("00:00");

            var dtWip = GetDataTable("select * from WipFirstInLastOutDetails where WoMovingStation!='' and WoInTime!='1900-01-01 00:00:00.000' order by wono");

            foreach (DataRow row in dtWip.Rows)
            {
                string pono = row["pono"].ToString() ?? "";
                string WoNo = row["WoNo"].ToString() ?? "";
                DateTime InDate = DateTime.Parse(DateTime.Parse(row["WoInTime"].ToString()!).ToString("yyyy-MM-dd"));
                TimeSpan InTime = TimeSpan.Parse(DateTime.Parse(row["WoInTime"].ToString()!).ToString("HH:mm:ss"));
                DateTime OutDate = DateTime.Parse(DateTime.Parse(row["WoOutTime"].ToString()!).ToString("yyyy-MM-dd"));
                TimeSpan OutTime = TimeSpan.Parse(DateTime.Parse(row["WoOutTime"].ToString()!).ToString("HH:mm:ss"));
                bool shift = bool.Parse(row["Shift"].ToString()!);

                if (InTime < endtime) Iendtime = TimeSpan.Parse("16:00");
                if (InTime > endtime) Iendtime = TimeSpan.Parse("18:00");
                if (OutTime < endtime) Oendtime = TimeSpan.Parse("16:00");
                if (OutTime > endtime) Oendtime = TimeSpan.Parse("18:00");

                if (shift)
                {
                    Iendtime = TimeSpan.Parse("23:59");
                    IBetweenDays = TimeSpan.Parse("00:01");
                    OBetweenDays = TimeSpan.Parse("23:59");
                }
                else
                {
                    IBetweenDays = TimeSpan.Parse("07:30");
                    OBetweenDays = TimeSpan.Parse("16:00");
                }

                if (InDate == OutDate)
                {
                    double TotalMinute = 0;
                    ProcessMinutes = OutTime - InTime;
                    TotalMinute = ProcessMinutes.TotalMinutes;
                    if (ProcessMinutes.TotalMinutes >= 510) TotalMinute -= 30;

                    ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                        pono + "','" + WoNo + "','" + InDate + "','" + InTime + "','" + OutDate + "','" + OutTime + "'," + TotalMinute + ")");
                }
                else
                {
                    double TotalMinute = 0;
                    ProcessMinutes = Iendtime - InTime;
                    TotalMinute = ProcessMinutes.TotalMinutes;
                    if (ProcessMinutes.TotalMinutes >= 510) TotalMinute -= 30;

                    ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                        pono + "','" + WoNo + "','" + InDate + "','" + InTime + "','" + InDate + "','" + Iendtime + "'," + TotalMinute + ")");

                    if (InDate < OutDate)
                    {
                        var AddDays = InDate;
                        for (var i = 1; AddDays < OutDate; i++)
                        {
                            TotalMinute = 0;
                            ProcessMinutes = OBetweenDays - IBetweenDays;
                            TotalMinute = ProcessMinutes.TotalMinutes;
                            if (ProcessMinutes.TotalMinutes >= 510) TotalMinute -= 30;

                            AddDays = AddDays.AddDays(1);
                            string[] leavedate = AddDays.ToString().Split(' ');
                            var chkifsunday = AddDays.DayOfWeek.ToString().ToUpper();

                            if (chkifsunday == "SUNDAY")
                            {
                                Iendtime = TimeSpan.Parse("23:59");
                                IBetweenDays = TimeSpan.Parse("00:01");
                                OBetweenDays = TimeSpan.Parse("06:00");
                                TotalMinute = 0;
                                ProcessMinutes = OBetweenDays - IBetweenDays;
                                TotalMinute = ProcessMinutes.TotalMinutes;
                                if (ProcessMinutes.TotalMinutes >= 510) TotalMinute -= 30;
                            }
                            else
                            {
                                if (InTime < endtime) Iendtime = TimeSpan.Parse("16:00");
                                if (InTime > endtime) Iendtime = TimeSpan.Parse("18:00");
                                if (OutTime < endtime) Oendtime = TimeSpan.Parse("16:00");
                                if (OutTime > endtime) Oendtime = TimeSpan.Parse("18:00");

                                if (shift)
                                {
                                    Iendtime = TimeSpan.Parse("23:59");
                                    IBetweenDays = TimeSpan.Parse("00:01");
                                    OBetweenDays = TimeSpan.Parse("23:59");
                                }
                                else
                                {
                                    IBetweenDays = TimeSpan.Parse("07:30");
                                    OBetweenDays = TimeSpan.Parse("16:00");
                                }
                            }

                            var dtLeave = GetDataTable("select * from Factory_leaves where Leave_date='" + leavedate[0] + "'");
                            if (dtLeave.Rows.Count == 0)
                            {
                                bool compensDate = false;
                                var dtComp = GetDataTable("select * from Factory_leaves where exec_comp_date='" + leavedate[0] + "'");
                                if (dtComp.Rows.Count > 0)
                                {
                                    compensDate = true;
                                    Iendtime = TimeSpan.Parse("23:59");
                                    IBetweenDays = TimeSpan.Parse("00:01");
                                    OBetweenDays = TimeSpan.Parse("06:00");
                                    TotalMinute = 0;
                                    ProcessMinutes = OBetweenDays - IBetweenDays;
                                    TotalMinute = ProcessMinutes.TotalMinutes;
                                    if (ProcessMinutes.TotalMinutes >= 510) TotalMinute -= 30;
                                }

                                if (chkifsunday != "SUNDAY" || compensDate)
                                {
                                    TotalMinute = 0;
                                    ProcessMinutes = OBetweenDays - IBetweenDays;
                                    TotalMinute = ProcessMinutes.TotalMinutes;
                                    if (ProcessMinutes.TotalMinutes >= 510) TotalMinute -= 30;

                                    if (AddDays != OutDate)
                                    {
                                        ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                                            pono + "','" + WoNo + "','" + AddDays + "','" + IBetweenDays + "','" + AddDays + "','" + OBetweenDays + "'," + TotalMinute + ")");
                                    }
                                }
                            }
                            else
                            {
                                if (shift)
                                {
                                    var previousday = AddDays.AddDays(-1);
                                    var dtPrevLeave = GetDataTable("select * from Factory_leaves where Leave_date='" + previousday + "'");
                                    if (dtPrevLeave.Rows.Count == 0)
                                    {
                                        if (AddDays == DateTime.Parse(leavedate[0]))
                                        {
                                            Iendtime = TimeSpan.Parse("23:59");
                                            IBetweenDays = TimeSpan.Parse("00:01");
                                            OBetweenDays = TimeSpan.Parse("06:00");
                                            TotalMinute = 0;
                                            ProcessMinutes = OBetweenDays - IBetweenDays;
                                            TotalMinute = ProcessMinutes.TotalMinutes;
                                            if (ProcessMinutes.TotalMinutes >= 510) TotalMinute -= 30;
                                        }
                                        if (AddDays != OutDate)
                                        {
                                            ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                                                pono + "','" + WoNo + "','" + AddDays + "','" + IBetweenDays + "','" + AddDays + "','" + OBetweenDays + "'," + TotalMinute + ")");
                                        }
                                    }
                                }
                            }
                        }
                    }

                    ProcessMinutes = OutTime - IBetweenDays;
                    double finalMinute = ProcessMinutes.TotalMinutes;
                    if (ProcessMinutes.TotalMinutes >= 510) finalMinute -= 30;

                    ExecuteNonQuery("insert into pullsystemdetails(PoNo,WoNo,In_Date,In_Time,Out_Date,Out_Time,ProcessMinutes)values('" +
                        pono + "','" + WoNo + "','" + OutDate + "','" + IBetweenDays + "','" + OutDate + "','" + OutTime + "'," + finalMinute + ")");
                }
            }
        }

        public static List<DateTime> GetSundaysBetween(DateTime start, DateTime end)
        {
            var result = new List<DateTime>();
            if (start > end) return result;

            start = start.Date;
            end = end.Date;

            int daysToSunday = ((int)DayOfWeek.Sunday - (int)start.DayOfWeek + 7) % 7;
            DateTime firstSunday = start.AddDays(daysToSunday);

            for (var d = firstSunday; d <= end; d = d.AddDays(7))
            {
                result.Add(d);
            }

            return result;
        }
    }
}
