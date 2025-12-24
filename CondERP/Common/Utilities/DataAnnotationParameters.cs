namespace CondERP.Common.Utilities
{
  public static class DataAnnotationParameters
  {
    // [PublicId] parameters.
    public const string publicIdPattern = @"^[\p{L}]{2}[\p{L}\d]{13}$";

    // [StorageCode] parameters.
    public const string storageCodePattern = @"^[a-zA-Z]{2}\d{4}$";

    // [Barcode] parameters.
    public const string barcodePattern = @"^\d{13}$";

    // [Amount] parameters.
    public const int amountMin = 1;
    public const int amountMax = 1000;

    // [Name] parameters.
    public const string companyNamePattern = @"^[\p{L}\d][\p{L}\d\s]{1,50}$";

    public const string personNamePattern = @"^[\p{L}][\p{L}\s]{1,50}$";

    // [Cpf] parameters.
    public const string cpfPattern = @"^\d{11}$";

    // [Cnpj] parameters.
    public const string cnpjPattern = @"^\d{14}$";

    // [Phone] and [Whatsapp] parameters.
    public const string phonePattern = @"^\d{10,11}$";

    // [Street], [Complement], [District] and [City] parameters.
    public const string addressPattern = @"^[\p{L}\d][\p{L}\d\s.,]{1,50}$";

    // [Number] parameters.
    public const string numberPattern = @"^\d{1,5}$";

    // [PostalCode] parameters.
    public const string postalCodePattern = @"^\d{8}$";

    // [Notes] parameters.
    public const int notesMaxLength = 500;
  }
}
