using System;
using System.Collections.Generic;
using System.Linq;

namespace DZ10
{
    public class EventManager
    {
        private readonly Random _random = new Random();

        // Группировка студентов по группам
        public Dictionary<string, List<Student>> GroupStudents(List<Student> all)
        {
            return all
                .GroupBy(s => s.Group)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        // Розыгрыш с учётом весов (халявщики имеют больший вес)
        public List<Student> Draw(List<Student> allStudents, Dictionary<string, int> requiredPerGroup, List<Student> willing)
        {
            var result = new List<Student>();
            var grouped = GroupStudents(allStudents);

            // Сначала добавляем желающих (но не больше лимита на группу)
            foreach (var w in willing)
            {
                if (!grouped.ContainsKey(w.Group)) continue;
                int needed = requiredPerGroup.ContainsKey(w.Group) ? requiredPerGroup[w.Group] : 0;
                if (result.Count(x => x.Group == w.Group) < needed)
                    result.Add(w);
            }

            // Затем добираем остальных по группам с весами
            foreach (var kvp in grouped)
            {
                string group = kvp.Key;
                int need = requiredPerGroup.ContainsKey(group) ? requiredPerGroup[group] : 0;

                // Уже выбранные из этой группы (желающие)
                int already = result.Count(s => s.Group == group);
                int remaining = need - already;
                if (remaining <= 0) continue;

                var candidates = kvp.Value.Where(s => !result.Contains(s)).ToList();
                // Вес: если пропустил 3 последних — вес 3, иначе 1
                var weighted = new List<Student>();
                foreach (var s in candidates)
                {
                    int weight = s.MissedLastThree >= 3 ? 3 : 1;
                    for (int i = 0; i < weight; i++)
                        weighted.Add(s);
                }

                for (int i = 0; i < remaining && weighted.Count > 0; i++)
                {
                    int idx = _random.Next(weighted.Count);
                    Student chosen = weighted[idx];
                    if (!result.Contains(chosen))
                    {
                        result.Add(chosen);
                        // Убираем все копии выбранного, чтобы не выбрать дважды
                        weighted.RemoveAll(s => s == chosen);
                    }
                    else
                    {
                        weighted.RemoveAt(idx);
                        i--; // повторяем попытку
                    }
                }
            }

            return result;
        }

        // Обновление статистики пропусков по последним 3 мероприятиям
        public void UpdateStats(List<Student> allStudents, Queue<Event> lastEvents)
        {
            foreach (var s in allStudents)
                s.MissedLastThree = 0;

            foreach (var ev in lastEvents)
            {
                var attendees = new HashSet<Student>(ev.Selected);
                foreach (var s in allStudents)
                {
                    if (attendees.Contains(s))
                        s.MissedLastThree = 0;
                    else
                        s.MissedLastThree++;
                }
            }
        }
    }
}