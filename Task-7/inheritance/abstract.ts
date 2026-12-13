abstract class Product {
    constructor(
        public name: string,
        public brand: string,
        public price: number
    ) {}

    abstract getProductDetails(): any[];

    applyDiscount(percentage: number): number {
        return this.price - this.price / percentage;
    }
}

class Ecommerce extends Product {
    getProductDetails(): any[] {
        return [this.name, this.price, this.brand];
    }
}

let e1 = new Ecommerce("laptop", "dell", 85000);

console.log(e1.getProductDetails());

console.log("20% discount applied : ", e1.applyDiscount(20));