using Chorniy.TaskPlanner.DataAccess.Abstractions;
using Chorniy.TaskPlanner.Domain.Models;
using Newtonsoft.Json;
using System.IO;

namespace Chorniy.TaskPlanner.DataAccess
{
    public class FileWorkItemsRepository : IWorkItemsRepository
    {
        private const string FileName = "work-items.json";
        private readonly Dictionary<Guid, WorkItem> _workItems;

        
        public FileWorkItemsRepository()
        {
            if (File.Exists(FileName) && new FileInfo(FileName).Length > 0)
            {
                string jsonContent = File.ReadAllText(FileName);

                
                var itemsArray = JsonConvert.DeserializeObject<WorkItem[]>(jsonContent) ?? Array.Empty<WorkItem>();

               
                _workItems = itemsArray.ToDictionary(item => item.Id);
            }
            else
            {
                _workItems = new Dictionary<Guid, WorkItem>();
            }
        }

       
        public Guid Add(WorkItem workItem)
        {
            var copy = workItem.Clone();
            copy.Id = Guid.NewGuid();
            _workItems.Add(copy.Id, copy);
            return copy.Id;
        }

        
        public void SaveChanges()
        {
            var itemsArray = _workItems.Values.ToArray();
            string jsonContent = JsonConvert.SerializeObject(itemsArray, Formatting.Indented);
            File.WriteAllText(FileName, jsonContent);
        }

        
        public WorkItem? Get(Guid id) => _workItems.GetValueOrDefault(id)?.Clone();

        public WorkItem[] GetAll() => _workItems.Values.Select(item => item.Clone()).ToArray();

        public bool Update(WorkItem workItem)
        {
            if (_workItems.ContainsKey(workItem.Id))
            {
                _workItems[workItem.Id] = workItem.Clone();
                return true;
            }
            return false;
        }

        public bool Remove(Guid id) => _workItems.Remove(id);
    }
}