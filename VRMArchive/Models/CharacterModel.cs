using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace VRMArchive.Models
{
    class CharacterModel
    {
        public string Name { get; set; }
        public ObservableCollection<VrmFileModel> VrmFiles { get; set; }

    }
}
