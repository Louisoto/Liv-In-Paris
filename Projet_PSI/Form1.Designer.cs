namespace Projet_PSI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtStartNode;
        private System.Windows.Forms.Button Dijkstra;
        private System.Windows.Forms.Button Information;
        private System.Windows.Forms.TextBox txtEndNode;
        private System.Windows.Forms.Button btnBellmanFord;
        private System.Windows.Forms.Button btnFloydWarshall;
        private System.Windows.Forms.Button btnAffichageNom;
        private System.Windows.Forms.Button btnColorierGraphe;

        private void InitializeComponent()
        {
            txtStartNode = new TextBox();
            Dijkstra = new Button();
            Information = new Button();
            txtEndNode = new TextBox();
            btnBellmanFord = new Button();
            btnFloydWarshall = new Button();
            btnAffichageNom = new Button();
            btnColorierGraphe = new Button();
            SuspendLayout();
            // 
            // txtStartNode
            // 
            txtStartNode.Location = new Point(828, 855);
            txtStartNode.Name = "txtStartNode";
            txtStartNode.Size = new Size(100, 27);
            txtStartNode.TabIndex = 0;
            // 
            // Dijkstra
            // 
            Dijkstra.Location = new Point(12, 848);
            Dijkstra.Name = "Dijkstra";
            Dijkstra.Size = new Size(147, 40);
            Dijkstra.TabIndex = 1;
            Dijkstra.Text = "Dijkstra";
            Dijkstra.UseVisualStyleBackColor = true;
            Dijkstra.Click += Dijkstra_Click;
            // 
            // Information
            // 
            Information.Location = new Point(474, 848);
            Information.Name = "Information";
            Information.Size = new Size(147, 40);
            Information.TabIndex = 2;
            Information.Text = "Informations station";
            Information.UseVisualStyleBackColor = true;
            Information.Click += Information_Click;
            // 
            // txtEndNode
            // 
            txtEndNode.Location = new Point(934, 855);
            txtEndNode.Name = "txtEndNode";
            txtEndNode.Size = new Size(100, 27);
            txtEndNode.TabIndex = 5;
            // 
            // btnBellmanFord
            // 
            btnBellmanFord.Location = new Point(165, 848);
            btnBellmanFord.Name = "btnBellmanFord";
            btnBellmanFord.Size = new Size(147, 40);
            btnBellmanFord.TabIndex = 6;
            btnBellmanFord.Text = "Bellman-Ford";
            btnBellmanFord.Click += BellmanFord_Click;
            // 
            // btnFloydWarshall
            // 
            btnFloydWarshall.Location = new Point(318, 848);
            btnFloydWarshall.Name = "btnFloydWarshall";
            btnFloydWarshall.Size = new Size(150, 40);
            btnFloydWarshall.TabIndex = 6;
            btnFloydWarshall.Text = "Floyd-Warshall";
            btnFloydWarshall.Click += btnFloydWarshall_Click;
            // 
            // btnAffichageNom
            // 
            btnAffichageNom.Location = new Point(627, 848);
            btnAffichageNom.Name = "btnAffichageNom";
            btnAffichageNom.Size = new Size(195, 40);
            btnAffichageNom.TabIndex = 7;
            btnAffichageNom.Text = "Afficher noms des stations";
            btnAffichageNom.UseVisualStyleBackColor = true;
            btnAffichageNom.Click += BtnAffichageNomStation_Click;
            // 
            // btnColorierGraphe
            // 
            btnColorierGraphe.Location = new Point(1432, 848);
            btnColorierGraphe.Name = "btnColorierGraphe";
            btnColorierGraphe.Size = new Size(147, 40);
            btnColorierGraphe.TabIndex = 8;
            btnColorierGraphe.Text = "Colorier Graphe";
            btnColorierGraphe.UseVisualStyleBackColor = true;
            btnColorierGraphe.Click += BtnColorierGraphe_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1600, 900);
            Controls.Add(txtEndNode);
            Controls.Add(Information);
            Controls.Add(Dijkstra);
            Controls.Add(txtStartNode);
            Controls.Add(btnBellmanFord);
            Controls.Add(btnFloydWarshall);
            Controls.Add(btnAffichageNom);
            Controls.Add(btnColorierGraphe);
            Name = "Form1";
            Text = "Le Metro de Paris";
            Paint += Form1_Paint;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
