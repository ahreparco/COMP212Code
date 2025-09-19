using System.Collections.Generic;
using System.Windows.Forms;

namespace DelegateDemoGUI
{
    public partial class Form1 : Form
    {
        List<FormPublisher> publisherList = new List<FormPublisher>();
        List<FormSubscriber> subscriberList = new List<FormSubscriber>();
        public Form1()
        {
            InitializeComponent();
            SetupAPP();
        }
        void SetupAPP()
        {
            FormPublisher pub = CreatePublisher();
            FormSubscriber sub = CreateSubscriber();
            pub.OnPublish += sub.MessageHandler;
        }
        FormPublisher CreatePublisher()
        {
            FormPublisher publisher = new FormPublisher(this, $"Publisher# {publisherList.Count}");
            publisherList.Add(publisher);
            publisher.Show();
            lblPublisherCount.Text = publisherList.Count.ToString();
            return publisher;
        }
        FormSubscriber CreateSubscriber()
        {
            FormSubscriber subscriber = new FormSubscriber(this, $"Subscriber# {subscriberList.Count}");
            subscriberList.Add(subscriber);
            subscriber.Show();
            lblSubscriberCount.Text = subscriberList.Count.ToString();
            return subscriber;
        }

        private void btnCreateSubscriber_Click(object sender, System.EventArgs e)
        {
            FormSubscriber sub = CreateSubscriber();
            foreach (FormPublisher pub in publisherList)
            {
                pub.OnPublish += sub.MessageHandler;
            }
        }
        private void btnCreatePublisher_Click(object sender, System.EventArgs e)
        {
            CreatePublisher();
        }
        public void Subscriber_Closed(object sender, FormClosedEventArgs e)
        {
            FormSubscriber sub = sender as FormSubscriber;
            subscriberList.Remove(sub);
        }
        public void Publisher_Closed(object sender, FormClosedEventArgs e)
        {
            FormPublisher pub = sender as FormPublisher;
            publisherList.Remove(pub);
        }
    }
}
