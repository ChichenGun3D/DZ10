using DZ10;

namespace DZ10
{
    // Делегат для сравнения двух книг (возвращает <0, 0 или >0)
    public delegate int BookComparer(Book x, Book y);
}