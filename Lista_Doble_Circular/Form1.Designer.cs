namespace Lista_Doble_Circular
{
	partial class Form1
	{
		/// <summary>
		/// Variable del diseñador necesaria.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Limpiar los recursos que se estén usando.
		/// </summary>
		/// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Código generado por el Diseñador de Windows Forms

		/// <summary>
		/// Método necesario para admitir el Diseñador. No se puede modificar
		/// el contenido de este método con el editor de código.
		/// </summary>
		private void InitializeComponent()
		{
			this.btnReverseShow = new System.Windows.Forms.Button();
			this.bntShow = new System.Windows.Forms.Button();
			this.btnClear = new System.Windows.Forms.Button();
			this.txtList = new System.Windows.Forms.TextBox();
			this.txtData = new System.Windows.Forms.TextBox();
			this.btnRemove = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// btnReverseShow
			// 
			this.btnReverseShow.Location = new System.Drawing.Point(245, 184);
			this.btnReverseShow.Name = "btnReverseShow";
			this.btnReverseShow.Size = new System.Drawing.Size(88, 23);
			this.btnReverseShow.TabIndex = 15;
			this.btnReverseShow.Text = "ToStringReverse";
			this.btnReverseShow.UseVisualStyleBackColor = true;
			this.btnReverseShow.Click += new System.EventHandler(this.btnReverseShow_Click_1);
			// 
			// bntShow
			// 
			this.bntShow.Location = new System.Drawing.Point(245, 155);
			this.bntShow.Name = "bntShow";
			this.bntShow.Size = new System.Drawing.Size(88, 23);
			this.bntShow.TabIndex = 14;
			this.bntShow.Text = "Show";
			this.bntShow.UseVisualStyleBackColor = true;
			this.bntShow.Click += new System.EventHandler(this.bntShow_Click_1);
			// 
			// btnClear
			// 
			this.btnClear.Location = new System.Drawing.Point(245, 126);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(88, 23);
			this.btnClear.TabIndex = 13;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = true;
			this.btnClear.Click += new System.EventHandler(this.btnClear_Click_1);
			// 
			// txtList
			// 
			this.txtList.Location = new System.Drawing.Point(442, 60);
			this.txtList.Multiline = true;
			this.txtList.Name = "txtList";
			this.txtList.Size = new System.Drawing.Size(232, 331);
			this.txtList.TabIndex = 12;
			// 
			// txtData
			// 
			this.txtData.Location = new System.Drawing.Point(126, 71);
			this.txtData.Name = "txtData";
			this.txtData.Size = new System.Drawing.Size(100, 20);
			this.txtData.TabIndex = 11;
			// 
			// btnRemove
			// 
			this.btnRemove.Location = new System.Drawing.Point(245, 97);
			this.btnRemove.Name = "btnRemove";
			this.btnRemove.Size = new System.Drawing.Size(88, 23);
			this.btnRemove.TabIndex = 10;
			this.btnRemove.Text = "Remove";
			this.btnRemove.UseVisualStyleBackColor = true;
			this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click_1);
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(245, 68);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(88, 23);
			this.btnAdd.TabIndex = 9;
			this.btnAdd.Text = "Add";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.btnReverseShow);
			this.Controls.Add(this.bntShow);
			this.Controls.Add(this.btnClear);
			this.Controls.Add(this.txtList);
			this.Controls.Add(this.txtData);
			this.Controls.Add(this.btnRemove);
			this.Controls.Add(this.btnAdd);
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btnReverseShow;
		private System.Windows.Forms.Button bntShow;
		private System.Windows.Forms.Button btnClear;
		private System.Windows.Forms.TextBox txtList;
		private System.Windows.Forms.TextBox txtData;
		private System.Windows.Forms.Button btnRemove;
		private System.Windows.Forms.Button btnAdd;
	}
}

