namespace QLSV
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tt_khoa = new System.Windows.Forms.ToolStripMenuItem();
            this.tt_sinhvien = new System.Windows.Forms.ToolStripMenuItem();
            this.tt_monhoc = new System.Windows.Forms.ToolStripMenuItem();
            this.tt_ketqua = new System.Windows.Forms.ToolStripMenuItem();
            this.thôngTinHọcPhíToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thôngTinLớpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thôngTinĐăngKýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thôngTinGiảngViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tìmKiếmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tìmKiếmTheoTênSinhViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.báoCáoInToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inDanhSáchSinhViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inKetQuaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsDangnhap = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.quảnLýToolStripMenuItem,
            this.tìmKiếmToolStripMenuItem,
            this.báoCáoInToolStripMenuItem,
            this.tsDangnhap});
            this.menuStrip1.Location = new System.Drawing.Point(14, 130);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 1, 0, 1);
            this.menuStrip1.Size = new System.Drawing.Size(490, 40);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thoátToolStripMenuItem});
            this.hệThốngToolStripMenuItem.Image = global::QLSV.Properties.Resources.system;
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(93, 38);
            this.hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Image = global::QLSV.Properties.Resources.logout;
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(105, 22);
            this.thoátToolStripMenuItem.Text = "Thoát";
            this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);
            // 
            // quảnLýToolStripMenuItem
            // 
            this.quảnLýToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tt_khoa,
            this.tt_sinhvien,
            this.tt_monhoc,
            this.tt_ketqua,
            this.thôngTinHọcPhíToolStripMenuItem,
            this.thôngTinLớpToolStripMenuItem,
            this.thôngTinĐăngKýToolStripMenuItem,
            this.thôngTinGiảngViênToolStripMenuItem});
            this.quảnLýToolStripMenuItem.Image = global::QLSV.Properties.Resources.manager;
            this.quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
            this.quảnLýToolStripMenuItem.Size = new System.Drawing.Size(84, 38);
            this.quảnLýToolStripMenuItem.Text = "Quản lý";
            // 
            // tt_khoa
            // 
            this.tt_khoa.Name = "tt_khoa";
            this.tt_khoa.Size = new System.Drawing.Size(184, 22);
            this.tt_khoa.Text = "Thông tin khoa";
            this.tt_khoa.Click += new System.EventHandler(this.tt_khoa_Click);
            // 
            // tt_sinhvien
            // 
            this.tt_sinhvien.Name = "tt_sinhvien";
            this.tt_sinhvien.Size = new System.Drawing.Size(184, 22);
            this.tt_sinhvien.Text = "Thông tin sinh viên";
            this.tt_sinhvien.Click += new System.EventHandler(this.tt_sinhvien_Click);
            // 
            // tt_monhoc
            // 
            this.tt_monhoc.Name = "tt_monhoc";
            this.tt_monhoc.Size = new System.Drawing.Size(184, 22);
            this.tt_monhoc.Text = "Thông tin môn học";
            this.tt_monhoc.Click += new System.EventHandler(this.tt_monhoc_Click);
            // 
            // tt_ketqua
            // 
            this.tt_ketqua.Name = "tt_ketqua";
            this.tt_ketqua.Size = new System.Drawing.Size(184, 22);
            this.tt_ketqua.Text = "Thông tin kết quả";
            this.tt_ketqua.Click += new System.EventHandler(this.tt_ketqua_Click);
            // 
            // thôngTinHọcPhíToolStripMenuItem
            // 
            this.thôngTinHọcPhíToolStripMenuItem.Name = "thôngTinHọcPhíToolStripMenuItem";
            this.thôngTinHọcPhíToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            this.thôngTinHọcPhíToolStripMenuItem.Text = "Thông tin học phí";
            this.thôngTinHọcPhíToolStripMenuItem.Click += new System.EventHandler(this.thôngTinHọcPhíToolStripMenuItem_Click);
            // 
            // thôngTinLớpToolStripMenuItem
            // 
            this.thôngTinLớpToolStripMenuItem.Name = "thôngTinLớpToolStripMenuItem";
            this.thôngTinLớpToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            this.thôngTinLớpToolStripMenuItem.Text = "Thông tin lớp";
            this.thôngTinLớpToolStripMenuItem.Click += new System.EventHandler(this.thôngTinLớpToolStripMenuItem_Click);
            // 
            // thôngTinĐăngKýToolStripMenuItem
            // 
            this.thôngTinĐăngKýToolStripMenuItem.Name = "thôngTinĐăngKýToolStripMenuItem";
            this.thôngTinĐăngKýToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            this.thôngTinĐăngKýToolStripMenuItem.Text = "Thông tin đăng ký";
            this.thôngTinĐăngKýToolStripMenuItem.Click += new System.EventHandler(this.thôngTinĐăngKýToolStripMenuItem_Click);
            // 
            // thôngTinGiảngViênToolStripMenuItem
            // 
            this.thôngTinGiảngViênToolStripMenuItem.Name = "thôngTinGiảngViênToolStripMenuItem";
            this.thôngTinGiảngViênToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            this.thôngTinGiảngViênToolStripMenuItem.Text = "Thông tin giảng viên";
            this.thôngTinGiảngViênToolStripMenuItem.Click += new System.EventHandler(this.thôngTinGiảngViênToolStripMenuItem_Click);
            // 
            // tìmKiếmToolStripMenuItem
            // 
            this.tìmKiếmToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tìmKiếmTheoTênSinhViênToolStripMenuItem});
            this.tìmKiếmToolStripMenuItem.Image = global::QLSV.Properties.Resources.search;
            this.tìmKiếmToolStripMenuItem.Name = "tìmKiếmToolStripMenuItem";
            this.tìmKiếmToolStripMenuItem.Size = new System.Drawing.Size(93, 38);
            this.tìmKiếmToolStripMenuItem.Text = "Tìm kiếm";
            // 
            // tìmKiếmTheoTênSinhViênToolStripMenuItem
            // 
            this.tìmKiếmTheoTênSinhViênToolStripMenuItem.Name = "tìmKiếmTheoTênSinhViênToolStripMenuItem";
            this.tìmKiếmTheoTênSinhViênToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.tìmKiếmTheoTênSinhViênToolStripMenuItem.Text = "Tìm kiếm theo tên sinh viên";
            this.tìmKiếmTheoTênSinhViênToolStripMenuItem.Click += new System.EventHandler(this.tìmKiếmTheoTênSinhViênToolStripMenuItem_Click);
            // 
            // báoCáoInToolStripMenuItem
            // 
            this.báoCáoInToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inDanhSáchSinhViênToolStripMenuItem,
            this.iToolStripMenuItem,
            this.inKetQuaToolStripMenuItem});
            this.báoCáoInToolStripMenuItem.Image = global::QLSV.Properties.Resources.print;
            this.báoCáoInToolStripMenuItem.Name = "báoCáoInToolStripMenuItem";
            this.báoCáoInToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 5, 5, 5);
            this.báoCáoInToolStripMenuItem.Size = new System.Drawing.Size(113, 38);
            this.báoCáoInToolStripMenuItem.Text = "Báo cáo - In";
            // 
            // inDanhSáchSinhViênToolStripMenuItem
            // 
            this.inDanhSáchSinhViênToolStripMenuItem.Name = "inDanhSáchSinhViênToolStripMenuItem";
            this.inDanhSáchSinhViênToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.inDanhSáchSinhViênToolStripMenuItem.Text = "In danh sách sinh viên";
            this.inDanhSáchSinhViênToolStripMenuItem.Click += new System.EventHandler(this.inDanhSáchSinhViênToolStripMenuItem_Click);
            // 
            // iToolStripMenuItem
            // 
            this.iToolStripMenuItem.Name = "iToolStripMenuItem";
            this.iToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.iToolStripMenuItem.Text = "In Đăng ký môn";
            this.iToolStripMenuItem.Click += new System.EventHandler(this.iToolStripMenuItem_Click);
            // 
            // inKetQuaToolStripMenuItem
            // 
            this.inKetQuaToolStripMenuItem.Name = "inKetQuaToolStripMenuItem";
            this.inKetQuaToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.inKetQuaToolStripMenuItem.Text = "In Học Phí";
            this.inKetQuaToolStripMenuItem.Click += new System.EventHandler(this.inKetQuaToolStripMenuItem_Click);
            // 
            // tsDangnhap
            // 
            this.tsDangnhap.Image = global::QLSV.Properties.Resources.login;
            this.tsDangnhap.Name = "tsDangnhap";
            this.tsDangnhap.Size = new System.Drawing.Size(101, 38);
            this.tsDangnhap.Text = "Đăng nhập";
            this.tsDangnhap.Click += new System.EventHandler(this.tsDangnhap_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(263, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(454, 31);
            this.label1.TabIndex = 3;
            this.label1.Text = "HỆ THỐNG QUẢN LÝ SINH VIÊN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(360, 76);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(228, 24);
            this.label2.TabIndex = 4;
            this.label2.Text = "HỮU TIẾN - XUÂN TRIỀU";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::QLSV.Properties.Resources.avatar;
            this.pictureBox1.Location = new System.Drawing.Point(26, 16);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(90, 83);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 460);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Main";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Main_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tt_khoa;
        private System.Windows.Forms.ToolStripMenuItem tt_sinhvien;
        private System.Windows.Forms.ToolStripMenuItem tt_monhoc;
        private System.Windows.Forms.ToolStripMenuItem tt_ketqua;
        private System.Windows.Forms.ToolStripMenuItem thôngTinHọcPhíToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thôngTinLớpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thôngTinĐăngKýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thôngTinGiảngViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tìmKiếmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem báoCáoInToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inDanhSáchSinhViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tìmKiếmTheoTênSinhViênToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripMenuItem tsDangnhap;
        private System.Windows.Forms.ToolStripMenuItem inKetQuaToolStripMenuItem;
    }
}