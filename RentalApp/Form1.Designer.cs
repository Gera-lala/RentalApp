using System.Drawing;
using System.Windows.Forms;

namespace RentalApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabEquipment = new System.Windows.Forms.TabPage();
            this.btnFilterCategory = new System.Windows.Forms.Button();
            this.cbFilterCategory = new System.Windows.Forms.ComboBox();
            this.btnRefreshEquip = new System.Windows.Forms.Button();
            this.btnDeleteEquip = new System.Windows.Forms.Button();
            this.btnEditEquip = new System.Windows.Forms.Button();
            this.btnAddEquip = new System.Windows.Forms.Button();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.tbPrice = new System.Windows.Forms.TextBox();
            this.tbName = new System.Windows.Forms.TextBox();
            this.dgEquip = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabClients = new System.Windows.Forms.TabPage();
            this.btnSearchClient = new System.Windows.Forms.Button();
            this.tbSearchClient = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnRefreshClients = new System.Windows.Forms.Button();
            this.btnDeleteClient = new System.Windows.Forms.Button();
            this.btnEditClient = new System.Windows.Forms.Button();
            this.btnAddClient = new System.Windows.Forms.Button();
            this.tbDocNumber = new System.Windows.Forms.TextBox();
            this.tbPhone = new System.Windows.Forms.TextBox();
            this.tbFullName = new System.Windows.Forms.TextBox();
            this.dgClients = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabRental = new System.Windows.Forms.TabPage();
            this.btnRefreshRental = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnRent = new System.Windows.Forms.Button();
            this.dpReturn = new System.Windows.Forms.DateTimePicker();
            this.dpRent = new System.Windows.Forms.DateTimePicker();
            this.cbClient = new System.Windows.Forms.ComboBox();
            this.cbEquip = new System.Windows.Forms.ComboBox();
            this.dgRental = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabEquipment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEquip)).BeginInit();
            this.tabClients.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgClients)).BeginInit();
            this.tabRental.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgRental)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabEquipment);
            this.tabControl1.Controls.Add(this.tabClients);
            this.tabControl1.Controls.Add(this.tabRental);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1265, 748);
            this.tabControl1.TabIndex = 0;
            // 
            // tabEquipment
            // 
            this.tabEquipment.Controls.Add(this.btnFilterCategory);
            this.tabEquipment.Controls.Add(this.cbFilterCategory);
            this.tabEquipment.Controls.Add(this.btnRefreshEquip);
            this.tabEquipment.Controls.Add(this.btnDeleteEquip);
            this.tabEquipment.Controls.Add(this.btnEditEquip);
            this.tabEquipment.Controls.Add(this.btnAddEquip);
            this.tabEquipment.Controls.Add(this.chkActive);
            this.tabEquipment.Controls.Add(this.cbCategory);
            this.tabEquipment.Controls.Add(this.tbPrice);
            this.tabEquipment.Controls.Add(this.tbName);
            this.tabEquipment.Controls.Add(this.dgEquip);
            this.tabEquipment.Controls.Add(this.label1);
            this.tabEquipment.Controls.Add(this.label2);
            this.tabEquipment.Controls.Add(this.label3);
            this.tabEquipment.Location = new System.Drawing.Point(4, 29);
            this.tabEquipment.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabEquipment.Name = "tabEquipment";
            this.tabEquipment.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabEquipment.Size = new System.Drawing.Size(1257, 715);
            this.tabEquipment.TabIndex = 0;
            this.tabEquipment.Text = "Оборудование";
            this.tabEquipment.UseVisualStyleBackColor = true;
            // 
            // btnFilterCategory
            // 
            this.btnFilterCategory.Location = new System.Drawing.Point(1105, 636);
            this.btnFilterCategory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFilterCategory.Name = "btnFilterCategory";
            this.btnFilterCategory.Size = new System.Drawing.Size(129, 31);
            this.btnFilterCategory.TabIndex = 13;
            this.btnFilterCategory.Text = "Фильтр";
            this.btnFilterCategory.UseVisualStyleBackColor = true;
            this.btnFilterCategory.Click += new System.EventHandler(this.btnFilterCategory_Click);
            // 
            // cbFilterCategory
            // 
            this.cbFilterCategory.FormattingEnabled = true;
            this.cbFilterCategory.Location = new System.Drawing.Point(894, 636);
            this.cbFilterCategory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbFilterCategory.Name = "cbFilterCategory";
            this.cbFilterCategory.Size = new System.Drawing.Size(184, 28);
            this.cbFilterCategory.TabIndex = 12;
            // 
            // btnRefreshEquip
            // 
            this.btnRefreshEquip.Location = new System.Drawing.Point(386, 613);
            this.btnRefreshEquip.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefreshEquip.Name = "btnRefreshEquip";
            this.btnRefreshEquip.Size = new System.Drawing.Size(103, 31);
            this.btnRefreshEquip.TabIndex = 11;
            this.btnRefreshEquip.Text = "Обновить";
            this.btnRefreshEquip.UseVisualStyleBackColor = true;
            this.btnRefreshEquip.Click += new System.EventHandler(this.btnRefreshEquip_Click);
            // 
            // btnDeleteEquip
            // 
            this.btnDeleteEquip.Location = new System.Drawing.Point(257, 613);
            this.btnDeleteEquip.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeleteEquip.Name = "btnDeleteEquip";
            this.btnDeleteEquip.Size = new System.Drawing.Size(103, 31);
            this.btnDeleteEquip.TabIndex = 10;
            this.btnDeleteEquip.Text = "Удалить";
            this.btnDeleteEquip.UseVisualStyleBackColor = true;
            this.btnDeleteEquip.Click += new System.EventHandler(this.btnDeleteEquip_Click);
            // 
            // btnEditEquip
            // 
            this.btnEditEquip.Location = new System.Drawing.Point(129, 613);
            this.btnEditEquip.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEditEquip.Name = "btnEditEquip";
            this.btnEditEquip.Size = new System.Drawing.Size(103, 31);
            this.btnEditEquip.TabIndex = 9;
            this.btnEditEquip.Text = "Изменить";
            this.btnEditEquip.UseVisualStyleBackColor = true;
            this.btnEditEquip.Click += new System.EventHandler(this.btnEditEquip_Click);
            // 
            // btnAddEquip
            // 
            this.btnAddEquip.Location = new System.Drawing.Point(9, 613);
            this.btnAddEquip.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddEquip.Name = "btnAddEquip";
            this.btnAddEquip.Size = new System.Drawing.Size(103, 31);
            this.btnAddEquip.TabIndex = 8;
            this.btnAddEquip.Text = "Добавить";
            this.btnAddEquip.UseVisualStyleBackColor = true;
            this.btnAddEquip.Click += new System.EventHandler(this.btnAddEquip_Click);
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Location = new System.Drawing.Point(1135, 448);
            this.chkActive.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(99, 24);
            this.chkActive.TabIndex = 7;
            this.chkActive.Text = "Активно";
            this.chkActive.UseVisualStyleBackColor = true;
            // 
            // cbCategory
            // 
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Location = new System.Drawing.Point(877, 444);
            this.cbCategory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(230, 28);
            this.cbCategory.TabIndex = 6;
            // 
            // tbPrice
            // 
            this.tbPrice.Location = new System.Drawing.Point(493, 444);
            this.tbPrice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbPrice.Name = "tbPrice";
            this.tbPrice.Size = new System.Drawing.Size(230, 26);
            this.tbPrice.TabIndex = 5;
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(129, 440);
            this.tbName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(230, 26);
            this.tbName.TabIndex = 4;
            // 
            // dgEquip
            // 
            this.dgEquip.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgEquip.Location = new System.Drawing.Point(13, 13);
            this.dgEquip.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgEquip.Name = "dgEquip";
            this.dgEquip.RowHeadersWidth = 62;
            this.dgEquip.Size = new System.Drawing.Size(1221, 400);
            this.dgEquip.TabIndex = 0;
            this.dgEquip.SelectionChanged += new System.EventHandler(this.dgEquip_SelectionChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 444);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Название";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(382, 444);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Цена в день";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(754, 447);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Категория";
            // 
            // tabClients
            // 
            this.tabClients.Controls.Add(this.btnSearchClient);
            this.tabClients.Controls.Add(this.tbSearchClient);
            this.tabClients.Controls.Add(this.label7);
            this.tabClients.Controls.Add(this.btnRefreshClients);
            this.tabClients.Controls.Add(this.btnDeleteClient);
            this.tabClients.Controls.Add(this.btnEditClient);
            this.tabClients.Controls.Add(this.btnAddClient);
            this.tabClients.Controls.Add(this.tbDocNumber);
            this.tabClients.Controls.Add(this.tbPhone);
            this.tabClients.Controls.Add(this.tbFullName);
            this.tabClients.Controls.Add(this.dgClients);
            this.tabClients.Controls.Add(this.label4);
            this.tabClients.Controls.Add(this.label5);
            this.tabClients.Controls.Add(this.label6);
            this.tabClients.Location = new System.Drawing.Point(4, 29);
            this.tabClients.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabClients.Name = "tabClients";
            this.tabClients.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabClients.Size = new System.Drawing.Size(1257, 715);
            this.tabClients.TabIndex = 1;
            this.tabClients.Text = "Клиенты";
            this.tabClients.UseVisualStyleBackColor = true;
            // 
            // btnSearchClient
            // 
            this.btnSearchClient.Location = new System.Drawing.Point(478, 594);
            this.btnSearchClient.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearchClient.Name = "btnSearchClient";
            this.btnSearchClient.Size = new System.Drawing.Size(129, 31);
            this.btnSearchClient.TabIndex = 14;
            this.btnSearchClient.Text = "Поиск";
            this.btnSearchClient.UseVisualStyleBackColor = true;
            this.btnSearchClient.Click += new System.EventHandler(this.btnSearchClient_Click);
            // 
            // tbSearchClient
            // 
            this.tbSearchClient.Location = new System.Drawing.Point(454, 549);
            this.tbSearchClient.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbSearchClient.Name = "tbSearchClient";
            this.tbSearchClient.Size = new System.Drawing.Size(184, 26);
            this.tbSearchClient.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(356, 552);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Поиск:";
            // 
            // btnRefreshClients
            // 
            this.btnRefreshClients.Location = new System.Drawing.Point(188, 655);
            this.btnRefreshClients.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefreshClients.Name = "btnRefreshClients";
            this.btnRefreshClients.Size = new System.Drawing.Size(103, 31);
            this.btnRefreshClients.TabIndex = 11;
            this.btnRefreshClients.Text = "Обновить";
            this.btnRefreshClients.UseVisualStyleBackColor = true;
            this.btnRefreshClients.Click += new System.EventHandler(this.btnRefreshClients_Click);
            // 
            // btnDeleteClient
            // 
            this.btnDeleteClient.Location = new System.Drawing.Point(188, 547);
            this.btnDeleteClient.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeleteClient.Name = "btnDeleteClient";
            this.btnDeleteClient.Size = new System.Drawing.Size(103, 31);
            this.btnDeleteClient.TabIndex = 10;
            this.btnDeleteClient.Text = "Удалить";
            this.btnDeleteClient.UseVisualStyleBackColor = true;
            this.btnDeleteClient.Click += new System.EventHandler(this.btnDeleteClient_Click);
            // 
            // btnEditClient
            // 
            this.btnEditClient.Location = new System.Drawing.Point(17, 655);
            this.btnEditClient.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEditClient.Name = "btnEditClient";
            this.btnEditClient.Size = new System.Drawing.Size(103, 31);
            this.btnEditClient.TabIndex = 9;
            this.btnEditClient.Text = "Изменить";
            this.btnEditClient.UseVisualStyleBackColor = true;
            this.btnEditClient.Click += new System.EventHandler(this.btnEditClient_Click);
            // 
            // btnAddClient
            // 
            this.btnAddClient.Location = new System.Drawing.Point(17, 547);
            this.btnAddClient.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddClient.Name = "btnAddClient";
            this.btnAddClient.Size = new System.Drawing.Size(103, 31);
            this.btnAddClient.TabIndex = 8;
            this.btnAddClient.Text = "Добавить";
            this.btnAddClient.UseVisualStyleBackColor = true;
            this.btnAddClient.Click += new System.EventHandler(this.btnAddClient_Click);
            // 
            // tbDocNumber
            // 
            this.tbDocNumber.Location = new System.Drawing.Point(884, 444);
            this.tbDocNumber.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbDocNumber.Name = "tbDocNumber";
            this.tbDocNumber.Size = new System.Drawing.Size(230, 26);
            this.tbDocNumber.TabIndex = 7;
            // 
            // tbPhone
            // 
            this.tbPhone.Location = new System.Drawing.Point(439, 441);
            this.tbPhone.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbPhone.Name = "tbPhone";
            this.tbPhone.Size = new System.Drawing.Size(230, 26);
            this.tbPhone.TabIndex = 6;
            // 
            // tbFullName
            // 
            this.tbFullName.Location = new System.Drawing.Point(77, 441);
            this.tbFullName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbFullName.Name = "tbFullName";
            this.tbFullName.Size = new System.Drawing.Size(230, 26);
            this.tbFullName.TabIndex = 5;
            // 
            // dgClients
            // 
            this.dgClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgClients.Location = new System.Drawing.Point(13, 13);
            this.dgClients.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgClients.Name = "dgClients";
            this.dgClients.RowHeadersWidth = 62;
            this.dgClients.Size = new System.Drawing.Size(1221, 400);
            this.dgClients.TabIndex = 0;
            this.dgClients.SelectionChanged += new System.EventHandler(this.dgClients_SelectionChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 444);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 20);
            this.label4.TabIndex = 1;
            this.label4.Text = "ФИО";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(336, 444);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Телефон";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(728, 444);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 20);
            this.label6.TabIndex = 3;
            this.label6.Text = "№ документа";
            // 
            // tabRental
            // 
            this.tabRental.Controls.Add(this.btnRefreshRental);
            this.tabRental.Controls.Add(this.btnReturn);
            this.tabRental.Controls.Add(this.btnRent);
            this.tabRental.Controls.Add(this.dpReturn);
            this.tabRental.Controls.Add(this.dpRent);
            this.tabRental.Controls.Add(this.cbClient);
            this.tabRental.Controls.Add(this.cbEquip);
            this.tabRental.Controls.Add(this.dgRental);
            this.tabRental.Controls.Add(this.label8);
            this.tabRental.Controls.Add(this.label9);
            this.tabRental.Controls.Add(this.label10);
            this.tabRental.Controls.Add(this.label11);
            this.tabRental.Location = new System.Drawing.Point(4, 29);
            this.tabRental.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabRental.Name = "tabRental";
            this.tabRental.Size = new System.Drawing.Size(1257, 715);
            this.tabRental.TabIndex = 2;
            this.tabRental.Text = "Прокат";
            this.tabRental.UseVisualStyleBackColor = true;
            // 
            // btnRefreshRental
            // 
            this.btnRefreshRental.Location = new System.Drawing.Point(309, 497);
            this.btnRefreshRental.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefreshRental.Name = "btnRefreshRental";
            this.btnRefreshRental.Size = new System.Drawing.Size(103, 31);
            this.btnRefreshRental.TabIndex = 11;
            this.btnRefreshRental.Text = "Обновить";
            this.btnRefreshRental.UseVisualStyleBackColor = true;
            this.btnRefreshRental.Click += new System.EventHandler(this.btnRefreshRental_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.Location = new System.Drawing.Point(167, 497);
            this.btnReturn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(103, 31);
            this.btnReturn.TabIndex = 10;
            this.btnReturn.Text = "Возврат";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnRent
            // 
            this.btnRent.Location = new System.Drawing.Point(13, 497);
            this.btnRent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRent.Name = "btnRent";
            this.btnRent.Size = new System.Drawing.Size(103, 31);
            this.btnRent.TabIndex = 9;
            this.btnRent.Text = "Выдать";
            this.btnRent.UseVisualStyleBackColor = true;
            this.btnRent.Click += new System.EventHandler(this.btnRent_Click);
            // 
            // dpReturn
            // 
            this.dpReturn.Location = new System.Drawing.Point(513, 452);
            this.dpReturn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dpReturn.Name = "dpReturn";
            this.dpReturn.Size = new System.Drawing.Size(230, 26);
            this.dpReturn.TabIndex = 8;
            // 
            // dpRent
            // 
            this.dpRent.Location = new System.Drawing.Point(131, 447);
            this.dpRent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dpRent.Name = "dpRent";
            this.dpRent.Size = new System.Drawing.Size(230, 26);
            this.dpRent.TabIndex = 7;
            // 
            // cbClient
            // 
            this.cbClient.FormattingEnabled = true;
            this.cbClient.Location = new System.Drawing.Point(492, 401);
            this.cbClient.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbClient.Name = "cbClient";
            this.cbClient.Size = new System.Drawing.Size(230, 28);
            this.cbClient.TabIndex = 6;
            // 
            // cbEquip
            // 
            this.cbEquip.FormattingEnabled = true;
            this.cbEquip.Location = new System.Drawing.Point(141, 400);
            this.cbEquip.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbEquip.Name = "cbEquip";
            this.cbEquip.Size = new System.Drawing.Size(230, 28);
            this.cbEquip.TabIndex = 5;
            // 
            // dgRental
            // 
            this.dgRental.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgRental.Location = new System.Drawing.Point(13, 13);
            this.dgRental.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgRental.Name = "dgRental";
            this.dgRental.RowHeadersWidth = 62;
            this.dgRental.Size = new System.Drawing.Size(1221, 373);
            this.dgRental.TabIndex = 0;
            this.dgRental.SelectionChanged += new System.EventHandler(this.dgRental_SelectionChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 404);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 20);
            this.label8.TabIndex = 1;
            this.label8.Text = "Оборудование";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(399, 403);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 20);
            this.label9.TabIndex = 2;
            this.label9.Text = "Клиент";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(13, 447);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(110, 20);
            this.label10.TabIndex = 3;
            this.label10.Text = "Дата выдачи";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(382, 452);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(123, 20);
            this.label11.TabIndex = 4;
            this.label11.Text = "Дата возврата";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1265, 748);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Прокат оборудования";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabEquipment.ResumeLayout(false);
            this.tabEquipment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEquip)).EndInit();
            this.tabClients.ResumeLayout(false);
            this.tabClients.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgClients)).EndInit();
            this.tabRental.ResumeLayout(false);
            this.tabRental.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgRental)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabEquipment;
        private TabPage tabClients;
        private TabPage tabRental;
        private DataGridView dgEquip;
        private TextBox tbName;
        private TextBox tbPrice;
        private ComboBox cbCategory;
        private CheckBox chkActive;
        private Button btnAddEquip;
        private Button btnEditEquip;
        private Button btnDeleteEquip;
        private Button btnRefreshEquip;
        private ComboBox cbFilterCategory;
        private Button btnFilterCategory;
        private Label label1;
        private Label label2;
        private Label label3;
        private DataGridView dgClients;
        private TextBox tbFullName;
        private TextBox tbPhone;
        private TextBox tbDocNumber;
        private Button btnAddClient;
        private Button btnEditClient;
        private Button btnDeleteClient;
        private Button btnRefreshClients;
        private TextBox tbSearchClient;
        private Button btnSearchClient;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private DataGridView dgRental;
        private ComboBox cbEquip;
        private ComboBox cbClient;
        private DateTimePicker dpRent;
        private DateTimePicker dpReturn;
        private Button btnRent;
        private Button btnReturn;
        private Button btnRefreshRental;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
    }
}

