interface Payment {
    totalPrice?: number;
    UPI(totalPrice: number): void;
    netBanking(totalPrice: number): void;
    cardPayment(totalPrice: number): void;
}
class PaymentProcess implements Payment {
    UPI(totalPrice: number): void {
        console.log(totalPrice, "Payment process using UPI");
    }
    netBanking(totalPrice: number): void {
        console.log(totalPrice, "Payment process using Net Banking");
    }
    cardPayment(totalPrice: number): void {
        console.log(totalPrice, "Payment process using Card Payment");
    }
}
let p1 = new PaymentProcess();

p1.UPI(4500);
p1.netBanking(20000);
p1.cardPayment(95000);