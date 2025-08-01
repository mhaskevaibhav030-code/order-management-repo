namespace Order_Management.UI.Views
{
    partial class ActivityView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Product");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Customer");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Order");
            this.trvActivity = new System.Windows.Forms.TreeView();
            this.grpActivity = new System.Windows.Forms.GroupBox();
            this.grpActivity.SuspendLayout();
            this.SuspendLayout();
            // 
            // trvActivity
            // 
            this.trvActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trvActivity.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trvActivity.Location = new System.Drawing.Point(11, 37);
            this.trvActivity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.trvActivity.Name = "trvActivity";
            treeNode1.Name = "nodeProduct";
            treeNode1.Text = "Product";
            treeNode2.Name = "nodeCustomer";
            treeNode2.Text = "Customer";
            treeNode3.Name = "nodeOrder";
            treeNode3.Text = "Order";
            this.trvActivity.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3});
            this.trvActivity.Size = new System.Drawing.Size(498, 432);
            this.trvActivity.TabIndex = 0;
            // 
            // grpActivity
            // 
            this.grpActivity.Controls.Add(this.trvActivity);
            this.grpActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpActivity.Location = new System.Drawing.Point(0, 0);
            this.grpActivity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpActivity.Name = "grpActivity";
            this.grpActivity.Padding = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.grpActivity.Size = new System.Drawing.Size(520, 481);
            this.grpActivity.TabIndex = 1;
            this.grpActivity.TabStop = false;
            this.grpActivity.Text = "Activity";
            // 
            // ActivityView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpActivity);
            this.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ActivityView";
            this.Size = new System.Drawing.Size(520, 481);
            this.grpActivity.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView trvActivity;
        private System.Windows.Forms.GroupBox grpActivity;
    }
}
