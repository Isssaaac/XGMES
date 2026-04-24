using System;
using System.Collections.Generic;
using System.Linq;
namespace FNMES.WebUI.API.agv
{
    // 工位类
    public class Station
    {
        public string Region { get; set; } // 工位编号
        public bool IsOccupied { get; set; } // 工位是否被占用

        public Station(string region, bool isOccupied)
        {
            Region = region;
            IsOccupied = isOccupied;
        }
    }

    // 工位组类
    public class Group
    {
        public int GGroup { get; set; } // 组编号
        public List<Station> Stations { get; set; } // 组中的工位列表

        public Group(int group)
        {
            GGroup = group;
            Stations = new List<Station>();
        }

        // 判断组中是否有任何工位已被占用
        public bool HasProduct => Stations.Any(s => s.IsOccupied);

        // 判断组中是否有任何空闲工位
        public bool HasEmptyStation => Stations.Any(s => !s.IsOccupied);

        // 获取组中第一个空闲的工位
        public Station GetFirstEmptyStation()
        {
            return Stations.FirstOrDefault(s => !s.IsOccupied);
        }

        // 向组中添加工位
        public void AddStation(Station station)
        {
            Stations.Add(station);
        }
    }

    // 工位分配器类
    public class MultiGroupAllocator
    {
        public List<Group> Groups { get; set; } // 工位组列表

        public MultiGroupAllocator()
        {
            Groups = new List<Group>();
        }

        // 分配工位
        public string AllocateStation()
        {
            // 找有产品的组
            var occupiedGroups = Groups.Where(g => g.HasProduct).ToList();
            // 找空位的组
            var emptyGroups = Groups.Where(g => g.HasEmptyStation).ToList();

            if (occupiedGroups.Count > 0)
            {
                // 有产品的组优先限制其他组空位使用
                var candidateGroups = emptyGroups.Except(occupiedGroups).ToList();
                if (candidateGroups.Count > 0)
                {
                    // 在非占用组里找空位放产品
                    foreach (var group in candidateGroups)
                    {
                        var station = group.GetFirstEmptyStation();
                        if (station != null)
                            return station.Region;
                    }
                }
                else
                {
                    // 所有组都有产品或占用，允许在已占用组内部放空位
                    foreach (var group in occupiedGroups)
                    {
                        var station = group.GetFirstEmptyStation();
                        if (station != null)
                            return station.Region;
                    }
                }
            }
            else
            {
                // 没有任何组有产品，优先组按顺序分配
                foreach (var group in Groups)
                {
                    var station = group.GetFirstEmptyStation();
                    if (station != null)
                        return station.Region;
                }
            }
            return "NO"; // 无空位
        }

        // 向工位分配器中添加组
        public void AddGroup(Group group)
        {
            Groups.Add(group);
        }
    }
}