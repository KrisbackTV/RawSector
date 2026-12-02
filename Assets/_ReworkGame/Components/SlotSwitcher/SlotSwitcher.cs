using UnityEngine;

public class SlotSwitcher : MonoBehaviour, IEntityModule
{

    private IEquipmentDataProvider _equipmentDataProvider;
    private IInputProvider _inputProvider;


    public void OnEntityInitializer(IEntityContext context)
    {
        if (context == null) return;

        _equipmentDataProvider = context.EquipmentDataProvider;
        _inputProvider = context.InputProvider;
    }

    private void Start()
    {
        Subscribe();
    }

    private void OnChangeSlot(int slotNum)
    {
        if (_equipmentDataProvider != null)
        {
            switch (slotNum)
            {
                case 1:
                    _equipmentDataProvider.ChangeActiveSlot(EquipmentType.PrimaryGun);
                    break;
            
                case 2:
                    _equipmentDataProvider.ChangeActiveSlot(EquipmentType.SecondaryGun);
                    break;
            
                case 3:
                    _equipmentDataProvider.ChangeActiveSlot(EquipmentType.Knife);
                    break;

                case 4:
                    _equipmentDataProvider.ChangeActiveSlot(EquipmentType.Grenade);
                    break;
            }
        }
    }


    private void Subscribe()
    {
        if (_inputProvider != null)
        {
            _inputProvider.OnSlotPressed += OnChangeSlot;
        }
    }

    private void UnSubscribe()
    {
        if (_inputProvider != null)
        {
            _inputProvider.OnSlotPressed -= OnChangeSlot;
        }
    }

    private void OnDestroy()
    {
        UnSubscribe();
    }
}
