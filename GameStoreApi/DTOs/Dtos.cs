using System.ComponentModel.DataAnnotations;

namespace GameStoreApi.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "Username là bắt buộc")]
    [RegularExpression(@"^[a-zA-Z0-9]{4,20}$", ErrorMessage = "Username 4-20 ký tự, chỉ gồm chữ cái không dấu và chữ số")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "DisplayName là bắt buộc")]
    [MaxLength(50, ErrorMessage = "DisplayName tối đa 50 ký tự")]
    public string DisplayName { get; set; } = null!;
}

public class LoginDto
{
    [Required(ErrorMessage = "Username là bắt buộc")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    public string Password { get; set; } = null!;
}

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Mật khẩu hiện tại là bắt buộc")]
    public string CurrentPassword { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu mới là bắt buộc")]
    [MinLength(6, ErrorMessage = "Mật khẩu mới tối thiểu 6 ký tự")]
    public string NewPassword { get; set; } = null!;
}

public class BuyItemDto
{
    [Required(ErrorMessage = "ItemId là bắt buộc")]
    public int ItemId { get; set; }

    [Range(1, 99, ErrorMessage = "Số lượng phải từ 1 đến 99")]
    public int Quantity { get; set; }
}

public class SellItemDto
{
    [Required(ErrorMessage = "ItemId là bắt buộc")]
    public int ItemId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
    public int Quantity { get; set; }
}

public class CreateItemDto
{
    [Required(ErrorMessage = "Tên vật phẩm là bắt buộc")]
    [MaxLength(50, ErrorMessage = "Tên vật phẩm tối đa 50 ký tự")]
    public string ItemName { get; set; } = null!;

    [Required(ErrorMessage = "Loại vật phẩm là bắt buộc")]
    public string Type { get; set; } = null!;

    [Range(1, 100000, ErrorMessage = "Giá phải từ 1 đến 100000")]
    public int Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Kho hàng phải từ 0 trở lên")]
    public int Stock { get; set; }
}

public class UpdateItemDto
{
    [Range(1, 100000, ErrorMessage = "Giá phải từ 1 đến 100000")]
    public int Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Kho hàng phải từ 0 trở lên")]
    public int Stock { get; set; }

    public bool IsActive { get; set; }
}

public class LockPlayerDto
{
    public bool IsLocked { get; set; }
}
