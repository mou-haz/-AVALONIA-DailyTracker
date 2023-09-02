namespace DailyTracker.Application.Models;

public partial class SettingsModel : BaseEntityViewWrapper<SettingsEntity>
{
    void SetDefaults()
    {
        SerialNumber = "AB12-CD34-51494-zc090";
        Webpage = "https:\\www.google.com";
        Phone = "01222222222";
        Email = "mouhamedessa149@duck.com";
        Address = "Test Address";
        UserName = "UserName Test";
    }

    public SettingsModel(SettingsEntity settingsEntity)
    {
        UpdateSource(settingsEntity);

#if DEBUG 
        SetDefaults();
#endif
    }

    public SettingsModel() : this(new()) { }

    public byte[] HashedMainpassword
    {
        get => BaseEntity.HashedMainpassword;
        set => SetProperty(BaseEntity.HashedMainpassword, value, BaseEntity, (o, v) => o.HashedMainpassword = v, true);
    }

    public string SerialNumber
    {
        get => BaseEntity.SerialNumber;
        set => SetProperty(BaseEntity.SerialNumber, value, BaseEntity, (o, v) => o.SerialNumber = v, true);
    }

    public string Webpage
    {
        get => BaseEntity.WebPage;
        set => SetProperty(BaseEntity.WebPage, value, BaseEntity, (o, v) => o.WebPage = v, true);
    }

    public string Phone
    {
        get => BaseEntity.Phone;
        set => SetProperty(BaseEntity.Phone, value, BaseEntity, (o, v) => o.Phone = v, true);
    }

    public string Email
    {
        get => BaseEntity.Email;
        set => SetProperty(BaseEntity.Email, value, BaseEntity, (o, v) => o.Email = v, true);
    }

    public string Address
    {
        get => BaseEntity.Address;
        set => SetProperty(BaseEntity.Address, value, BaseEntity, (o, v) => o.Address = v, true);
    }

    public string UserName
    {
        get => BaseEntity.UserName;
        set => SetProperty(BaseEntity.UserName, value, BaseEntity, (o, v) => o.UserName = v, true);
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        ValidateAllProperties();
    }

    public override void Merge(ObservableValidator model) => throw new NotImplementedException();
    public override void NonEmptyMerge(ObservableValidator source) => throw new NotImplementedException();
    public override bool IsEqual(BaseModel model) => throw new NotImplementedException();
}
