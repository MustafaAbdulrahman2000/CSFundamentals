namespace Lecture_012;

public delegate void StockPriceChangeHandler(Stock stock, decimal oldPrice);
public class Stock
{
    private readonly string? _stockName;
    private decimal _stockPrice;
    public event StockPriceChangeHandler? OnPriceChanged;

    public Stock(string stockName)
    {
        this._stockName = stockName;       
    }

    public string StockName => this._stockName;
    public decimal StockPrice
    {
        get 
        {
            return this._stockPrice;
        }
        set 
        {
            this._stockPrice = value;
        }
    }

    public void ChangeStockPriceBy(decimal percent)
    {
        decimal oldPrice = this._stockPrice;
        this._stockPrice += Math.Round((this._stockPrice * percent),2);

        if (OnPriceChanged is not null)
        {
            OnPriceChanged(this,oldPrice);
        }
    }

}
