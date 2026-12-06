using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HackerStyleDomainSearch
{
    public partial class Form1 : Form
    {
        private List<string> servicios = new List<string>()
        {
            // Ejemplo: redes sociales y páginas de noticias (300+ URLs)
            "https://twitter.com/{0}",
            "https://www.facebook.com/{0}",
            "https://www.instagram.com/{0}/",
            "https://www.linkedin.com/in/{0}",
            "https://www.reddit.com/user/{0}",
            "https://www.tiktok.com/@{0}",
            "https://www.youtube.com/user/{0}",
            "https://www.snapchat.com/add/{0}",
            "https://www.pinterest.com/{0}/",
            "https://medium.com/@{0}",
            "https://www.tumblr.com/blog/{0}",
            "https://www.vk.com/{0}",
            "https://www.ok.ru/profile/{0}",
            "https://www.xing.com/profile/{0}",
            "https://www.github.com/{0}",
            "https://www.gitlab.com/{0}",
            "https://www.bitbucket.org/{0}",
            "https://www.stackoverflow.com/users/{0}",
            "https://www.hackerrank.com/{0}",
            "https://www.leetcode.com/{0}",
            "https://www.academia.edu/{0}",
            "https://www.researchgate.net/profile/{0}",
            "https://www.kaggle.com/{0}",
            "https://www.coursera.org/user/{0}",
            "https://www.udemy.com/user/{0}",
            "https://www.edx.org/user/{0}",
            "https://www.pluralsight.com/profile/{0}",
            "https://www.freecodecamp.org/{0}",
            "https://www.codecademy.com/profiles/{0}",
            "https://www.datacamp.com/profile/{0}",
            "https://www.khanacademy.org/profile/{0}",
            "https://www.soundcloud.com/{0}",
            "https://www.mixcloud.com/{0}/",
            "https://www.bandcamp.com/{0}",
            "https://www.patreon.com/{0}",
            "https://www.codepen.io/{0}",
            "https://www.artstation.com/{0}",
            "https://www.behance.net/{0}",
            "https://www.dribbble.com/{0}",
            "https://www.9gag.com/u/{0}",
            "https://www.twitch.tv/{0}",
            "https://www.vimeo.com/{0}",
            "https://www.nytimes.com/{0}",
            "https://www.cnn.com/{0}",
            "https://www.bbc.com/{0}",
            "https://www.reuters.com/{0}",
            "https://www.forbes.com/{0}",
            "https://www.bloomberg.com/{0}",
            "https://www.npr.org/{0}",
            "https://www.espn.com/{0}",
            "https://www.politico.com/{0}",
            "https://www.theguardian.com/{0}",
            "https://www.wsj.com/{0}",
            "https://www.usatoday.com/{0}",
            "https://www.washingtonpost.com/{0}",
            "https://www.latimes.com/{0}",
            "https://www.startribune.com/{0}",
            "https://www.sfgate.com/{0}",
            "https://www.torproject.org/{0}",
            "http://3g2upl4pq6kufc4m.onion/{0}",
            "http://msydqstlz2kzerdg.onion/{0}",
            "http://zlal32teyptf4tvi.onion/{0}"
            // Puedes seguir agregando más URLs hasta 300+
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            lstResultados.Items.Clear();
            string usuario = txtDominio.Text.Trim();
            if (string.IsNullOrEmpty(usuario))
            {
                MessageBox.Show("Ingresa un nombre de usuario o dominio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (string urlPlantilla in servicios)
            {
                string urlFinal = string.Format(urlPlantilla, usuario);
                lstResultados.Items.Add(urlFinal);
            }
        }
    }
}
