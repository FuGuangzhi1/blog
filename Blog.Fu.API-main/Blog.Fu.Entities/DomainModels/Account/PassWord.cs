namespace Blog.Fu.Entities.DomainModels.Account;

[Table("PassWord")]
public class PassWord : BaseModel
{
    [MaxLength(length: 500)]
    public string NewPassWord { get; set; } = null!;
    public Guid? UserID { get; set; }

    [JsonIgnore] public User? User { get; set; }
}

