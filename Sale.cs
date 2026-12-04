public class Sale {
    public int Id { get; private set; }
    public Product? TargetProduct { get; private set; }
    public bool IsFinished { get; private set; }

    public Sale(int id) {
        Id = id;
        TargetProduct = null;
        IsFinished = false;
    }

    public bool TryStart(Product product) {
        if (IsFinished) return false;
        if (TargetProduct != null) return false;
        if (product.Quantity <= 0) return false;

        TargetProduct = product;
        return true;
    }

    public bool TryFinish() {
        if (IsFinished) return false;
        if (TargetProduct == null) return false;

        // Продаем 1 штуку
        if (TargetProduct.Sell(1)) {
            IsFinished = true;
            return true;
        }
        return false;
    }
}