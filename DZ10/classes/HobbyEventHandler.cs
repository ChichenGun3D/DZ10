using System;

namespace DZ10
{
    // Делегат для обработки события: передает название события и человека
    public delegate void HobbyEventHandler(Person person, string eventName);
}