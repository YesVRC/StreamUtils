using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinUI.Models;

public class ChatMessage
{
    [Key]
    public required string MessageID { get; set; }
    public required string SentBy { get; set; }
    public required string Message { get; set; }
    public required bool SuperChat { get; set; }
    public required DateTime Timestamp { get; set; }

}
