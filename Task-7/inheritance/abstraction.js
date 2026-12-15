"use strict";
class PaymentProcess {
    UPI(totalPrice) {
        console.log(totalPrice, "Payment process using UPI");
    }
    netBanking(totalPrice) {
        console.log(totalPrice, "Payment process using Net Banking");
    }
    cardPayment(totalPrice) {
        console.log(totalPrice, "Payment process using Card Payment");
    }
}
let p1 = new PaymentProcess();
p1.UPI(4500);
p1.netBanking(20000);
p1.cardPayment(95000);
