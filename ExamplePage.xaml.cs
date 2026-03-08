using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Messaging;
using DockablePaneExample.Messages;

namespace DockablePaneExample
{    
    public partial class ExamplePage : Page, IRecipient<SelectedIdsMessage>
    {
        public ExamplePage()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            StrongReferenceMessenger.Default.UnregisterAll(this);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            StrongReferenceMessenger.Default.Register<SelectedIdsMessage>(this);
        }

        public void Receive(SelectedIdsMessage message)
        {
            MessageTextBlock.Text = message.Message;
        }
    }
}
