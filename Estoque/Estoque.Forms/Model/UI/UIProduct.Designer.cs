namespace Estoque.Forms.Model.UI
{
    partial class UIProduct
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            pnlBody = new StylePanel();
            lblProductName = new Label();
            pictureBox1 = new PictureBox();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlBody
            // 
            pnlBody.BackColor = SystemColors.Window;
            pnlBody.BorderColor = Color.DimGray;
            pnlBody.BorderSize = 1;
            pnlBody.Controls.Add(pictureBox1);
            pnlBody.Controls.Add(lblProductName);
            pnlBody.CornerRadius = 30;
            pnlBody.GradientEnd = Color.White;
            pnlBody.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            pnlBody.GradientStart = Color.White;
            pnlBody.Location = new Point(3, 3);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(165, 161);
            pnlBody.TabIndex = 0;
            pnlBody.UseGradient = false;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(59, 93);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(42, 15);
            lblProductName.TabIndex = 0;
            lblProductName.Text = "Name:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(35, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(89, 79);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // UIProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlBody);
            Name = "UIProduct";
            Size = new Size(171, 167);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private StylePanel pnlBody;
        private PictureBox pictureBox1;
        private Label lblProductName;
    }
}
