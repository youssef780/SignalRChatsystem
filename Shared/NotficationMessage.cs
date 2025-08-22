using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorChatSignalR.Shared
{
    public class NotficationMessage
    {
        public int MsgId { get; set; }
        public string SenderName { get; set; }
        public string RecieverName { get; set; }
        public string MsgTitle { get; set; }
        public string MsgBody { get; set; }
        public DateTime MsgDate { get; set; }
        public string MsgDatest => this.MsgDate.ToString("dd-MMM-yyyyy");
    }
}
