"use strict";
class Product {
    name;
    brand;
    price;
    constructor(name, brand, price) {
        this.name = name;
        this.brand = brand;
        this.price = price;
    }
    applyDiscount(percentage) {
        return this.price - this.price / percentage;
    }
}
class Ecommerce extends Product {
    getProductDetails() {
        return [this.name, this.price, this.brand];
    }
}
let e1 = new Ecommerce("laptop", "dell", 85000);
console.log(e1.getProductDetails());
console.log("20% discount applied : ", e1.applyDiscount(20));
