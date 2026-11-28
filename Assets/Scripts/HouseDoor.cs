public class HouseDoor : Interactable {
    public int houseId;
    public string houseName;

    void Start() {
        prompt = "Enter " + houseName;
    }

    public override void Interact() {
        SceneTransition.EnterHouse(houseId, houseName);
    }
}
