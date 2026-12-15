
class Demo {
    title: string;

    constructor(title: string) {
        this.title = title;
    }

    display(): void {
        console.log("Title:", this.title);
    }
}

class Test extends Demo {
    testMethod(): void {
        console.log(`${this.title} - Test Method Executed...`);
    }
}

let obj = new Test("TypeScript");

obj.display();
obj.testMethod();
