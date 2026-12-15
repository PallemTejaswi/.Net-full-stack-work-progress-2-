"use strict";
class College {
    name;
    location;
    static c2;
    static count = 0;
    constructor(name, location) {
        this.name = name;
        this.location = location;
    }
    static createObject(name, loc) {
        if (this.count <= 1) {
            this.c2 = new College(name, loc);
            this.count++;
            console.log("Object created successfully");
            console.log("College Name:", this.c2.name);
            console.log("College Location:", this.c2.location);
        }
        else {
            console.log("Failed to create Object. Limit reached");
        }
    }
}
College.createObject("RVIT", "Guntur");
College.createObject("GEC", "Gudlavalleru");
College.createObject("ABC", "Vijayawada");
