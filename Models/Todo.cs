using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LapTrinhWebB4.Models;

public class Todo
{
    [DisplayName("Mã công việc")]
    [Required(ErrorMessage = "Bắt buộc nhập mã công việc")]
    public int Id { get; set; }

    [DisplayName("Tên công việc")]
    [Required(ErrorMessage = "Bắt buộc nhập tên công việc")]
    public string Name { get; set; } = string.Empty;

    [DisplayName("Trạng thái hoàn thành")]
    public bool IsCompleted { get; set; }
}
