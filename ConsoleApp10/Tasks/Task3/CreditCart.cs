using System.Text.RegularExpressions;

namespace ConsoleApp10.Tasks.Task3;

public class CreditCard
{
    private string _cardNumber;
    private string _fullName;
    private DateTime _cardExpirationDate;
    private string _pinCode;
    private decimal _creditLimit;
    private decimal _totalAmount;

    
    public decimal TargetAmount { get; } = 10000;

    private bool _targetReached;

   
    public event Action<decimal> BalanceReplenished;
    public event Action<decimal> BalanceSubtracted; 
    public event Action<decimal> CreditStarted;
    public event Action<decimal> TargetAmountReached;
    public event Action<string> PinCodeChanged; 

    
    public string CardNumber
    {
        get => _cardNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("CardNumber cannot be empty or null");
            _cardNumber = value;
        }
    }

    public string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("FullName cannot be empty or null");
            _fullName = value;
        }
    }

    public DateTime CardExpirationDate
    {
        get => _cardExpirationDate;
        set
        {
            if (value.Date < DateTime.Today)
                throw new ArgumentException("Expiration date cannot be in the past");
            _cardExpirationDate = value;
        }
    }

    public string PinCode
    {
        get => _pinCode;
        private set 
        {
            if (!Regex.IsMatch(value, @"^\d{4}$"))
                throw new ArgumentException("PinCode must contain exactly 4 digits");
            _pinCode = value;
        }
    }

    public decimal CreditLimit
    {
        get => _creditLimit;
        set
        {
            if (value < 0)
                throw new ArgumentException("CreditLimit cannot be less than zero");
            _creditLimit = value;
        }
    }

    public decimal TotalAmount
    {
        get => _totalAmount;
        private set
        {
            if (value < 0)
                throw new ArgumentException("TotalAmount cannot be less than zero");
            _totalAmount = value;
        }
    }
    
    protected void OnBalanceReplenished(decimal amount) => BalanceReplenished?.Invoke(amount);
    protected void OnBalanceSubtracted(decimal amount) => BalanceSubtracted?.Invoke(amount);
    protected void OnCreditStarted(decimal amount) => CreditStarted?.Invoke(amount);
    protected void OnTargetAmountReached(decimal amount) => TargetAmountReached?.Invoke(amount);
    protected void OnPinCodeChanged(string newPin) => PinCodeChanged?.Invoke(newPin);
    
    public void ChangePinCode(string newPinCode)
    {
        if (newPinCode == null)
            throw new ArgumentNullException(nameof(newPinCode));

        PinCode = newPinCode;
        OnPinCodeChanged(newPinCode); 
    }
    public void Replenish(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero");

        TotalAmount += amount;
        OnBalanceReplenished(amount);
        
        if (!_targetReached && TotalAmount >= TargetAmount)
        {
            _targetReached = true;
            OnTargetAmountReached(TotalAmount);
        }
    }

    public void Spend(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");
        
        if (TotalAmount >= amount)
        {
            TotalAmount -= amount;
            OnBalanceSubtracted(amount); 
            return;
        }
        
        decimal creditUsed = amount - TotalAmount;

        if (creditUsed > CreditLimit)
            throw new InvalidOperationException("Credit limit exceeded");

        TotalAmount = 0;
        CreditLimit -= creditUsed;

        OnBalanceSubtracted(amount);  
        OnCreditStarted(creditUsed);  
    }
}
