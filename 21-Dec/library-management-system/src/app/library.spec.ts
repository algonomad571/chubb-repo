import { Library } from './library';

describe('Library', () => {
    let library: Library;

    beforeEach(() => {
        library = new Library();
    });

    // 1. Check initial book count
    it('should have an initial book count of 50', () => {
        expect(library.getAvailableBooks()).toBe(50);
    });

    // 2. Add 10 books
    it('should add 10 books and return 60', () => {
        library.addBooks(10);
        expect(library.getAvailableBooks()).toBe(60);
    });

    // 3. Borrow 5 books
    it('should borrow 5 books and return 45', () => {
        library.borrowBooks(5);
        expect(library.getAvailableBooks()).toBe(45);
    });

    // 4. Attempt to borrow 60 books
    it('should reject borrowing 60 books and keep count at 50', () => {
        expect(() => library.borrowBooks(60)).toThrowError('Not enough books available.');
        expect(library.getAvailableBooks()).toBe(50);
    });

    // 5. Borrow 10 books and return 5
    it('should have 45 books after borrowing 10 and returning 5', () => {
        library.borrowBooks(10);
        library.returnBooks(5);
        expect(library.getAvailableBooks()).toBe(45);
    });

    // 6. Check availability of 20 books
    it('should return true when checking availability of 20 books', () => {
        expect(library.isAvailable(20)).toBe(true);
    });

    // 7. Check availability of 100 books
    it('should return false when checking availability of 100 books', () => {
        expect(library.isAvailable(100)).toBe(false);
    });

    // 8. Attempt to add a negative quantity
    it('should reject adding a negative quantity and keep count at 50', () => {
        expect(() => library.addBooks(-5)).toThrowError('Quantity must be positive.');
        expect(library.getAvailableBooks()).toBe(50);
    });
});