using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinUI.Models;

public class KV
{
    [Key]
    public required string Key { get; set; }
    public required string Value { get; set; }
}
