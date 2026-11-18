using UnityEngine;

public class StartInspectionObjectInteractive : Interactive
{
    //[Header("Oбъекта для просмотра")]   
    private InspectionObjectInteractive _gameInspectionObject;

    public override MouseVariant CursorVariant => MouseVariant.Interactive;

    private void Start()
    {
        base.Start();
        _gameInspectionObject = transform.parent.GetComponentInChildren<InspectionObjectInteractive>(true);
        if (_gameInspectionObject == null)
            Debug.Log($"Ошибка! На объекте {this.gameObject.name} нет ссылки. У родителя должны быть два объекта: для мира и для осмотра с двумя разными скриптами");
    }

    protected override void StartInteractive()
    {       
        _gameInspectionObject.gameObject.SetActive(true);
        this.gameObject.SetActive(false);        
    }   
}
