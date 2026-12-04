public class Sale {
    public int Id { get; private set; }
    public Product? TargetProduct { get; private set; }
    public SaleStatus Status { get; private set; }

    public Sale(int id) {
        Id = id;
        TargetProduct = null;
        Status = SaleStatus.Open;
    }

    public bool TryStart(Product product) {
        if (Status != SaleStatus.Open) {
            return false;
        }
        if (product.Quantity <= 0) {
            return false;
        }

        TargetProduct = product;
        Status = SaleStatus.Active;
        return true;
    }

    public bool TryFinish() {
        if (Status != SaleStatus.Active) {
            return false;
        }
        if (TargetProduct == null) {
            return false;
        }

        if (TargetProduct.Sell(1)) {
            Status = SaleStatus.Finished;
            return true;
        }
        return false;
    }

    public bool TryCancel() {
        if (Status != SaleStatus.Open && Status != SaleStatus.Active) {
            return false;
        }

        Status = SaleStatus.Cancelled;
        return true;
    }
}