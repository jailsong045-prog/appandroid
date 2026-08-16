using appandroid.Models;

namespace appandroid.Views
{
    public partial class ListaProduto : ContentPage
    {
        public ListaProduto()
        {
            InitializeComponent();
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();
            var lista = await App.Database.GetAll();
            lst_produtos.ItemsSource = lista;
        }

        private async void OnInsertClicked(object sender, EventArgs e)
        {
            Produto p = new Produto
            {
                Descricao = "Produto Exemplo",
                Quantidade = 1,
                Preco = 15.90
            };

            await App.Database.Insert(p);
            lst_produtos.ItemsSource = await App.Database.GetAll();
        }
    }
}