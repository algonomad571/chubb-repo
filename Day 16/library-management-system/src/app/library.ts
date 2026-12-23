export class Library {
    private availableBooks = 50;

    getAvailableBooks(): number {
        return this.availableBooks;
    }

    addBooks(quantity: number): void {
        if (quantity <= 0) throw new Error('Quantity must be positive.');
        this.availableBooks += quantity;
    }

    borrowBooks(quantity: number): void {
        if (quantity <= 0) {
            throw new Error('Quantity must be positive.');
        }
        if (quantity > this.availableBooks) {
            throw new Error('Not enough books available.');
        }
        this.availableBooks -= quantity;
    }

    returnBooks(quantity: number): void {
        if (quantity <= 0) {
            throw new Error('Quantity must be positive.');
        }
        this.availableBooks += quantity;
    }

    isAvailable(quantity: number): boolean {
        return quantity >= 0 && this.availableBooks >= quantity;
    }
}

