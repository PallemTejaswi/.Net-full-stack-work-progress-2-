"use strict";
class Demo {
    title;
    constructor(title) {
        this.title = title;
    }
    display() {
        console.log("Title:", this.title);
    }
}
class Test extends Demo {
    testMethod() {
        console.log(`${this.title} - Test Method Executed...`);
    }
}
let obj = new Test("TypeScript");
obj.display();
obj.testMethod();
