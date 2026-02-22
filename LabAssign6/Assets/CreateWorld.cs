using UnityEngine;

public class CreateWorld : MonoBehaviour
{
    public int sizeOfForest;
    public int pyramidSize;
    public GameObject[] trees;
    public GameObject[] cubes;
    GameObject forestParent;
    GameObject pyramidParent;

    void Start()
    {
        //stop script if bounds are not met
        if(pyramidSize > 10 || pyramidSize < 3)
        {
            return;
        }
        CreateGround();
        
        CreateForest();

        CreatePyramid();
    }


    void CreateGround()
    {
        //creating the plane
        GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);

        //creating the color and applying it
        Renderer planeRenderer = plane.GetComponent<Renderer>();
        Color pink = new Color(0.8588236f, 0.4392157f, 0.5764706f, 1f);
        planeRenderer.material.color = pink;
    }

    void CreateForest()
    {
        //initilizing array
        trees = new GameObject[sizeOfForest];

        //making a parent object for hierarchy
        forestParent = new GameObject("Forest");

        //create the forest
        for(int i = 0;i<sizeOfForest; i++)
        {
            //creates each cylinder
            GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);

            //random position for each tree
            float xPos = Random.Range(-4.8f, -1f);
            float zPos = Random.Range(-4f, 4f);

            cylinder.transform.position = new Vector3(xPos, 0.5f, zPos);

            //random sizes for each tree
            float randomHeight = Random.Range(0.5f,2f);
            float randomWidth1 = Random.Range(0.3f,1.5f);
            float randomWidth2 = Random.Range(0.3f,1.5f);

            cylinder.transform.localScale = new Vector3(randomWidth1,randomHeight,randomWidth2);


            //coloring each tree
            Renderer cylinderRenderer = cylinder.GetComponent<Renderer>();
            cylinderRenderer.material.color = Color.green;
            cylinder.transform.parent = forestParent.transform;

            //saving to array
            trees[i] = cylinder;
        }
    }

    void CreatePyramid()
    {
        //parent object for hierarchy
        pyramidParent = new GameObject("Pyramid");

        //cube initializing
        float cubeSize = 0.5f;     
        float spacing = 0.05f;
        float startX = 2f;
        float startZ = 0f;

        //loops through each level
        for (int level = 0; level < pyramidSize; level++)
            {
                //reduce each size by 1
                int currentSize = pyramidSize - level;

                //creates a random color for the level
                Color levelColor = new Color(Random.Range(0f, 1f),Random.Range(0f, 1f),Random.Range(0f, 1f));

                //calculate the total width of the level with the spacing
                float totalWidth = currentSize * cubeSize + (currentSize - 1) * spacing;

                //create grid of cubes for x and z
                for (int x = 0; x < currentSize; x++)
                {
                    for (int z = 0; z < currentSize; z++)
                    {
                        //creates the primitive
                        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

                        //calculates all the positions
                        float xPos = startX + x * (cubeSize + spacing)- totalWidth / 2f+ cubeSize / 2f;
                        float yPos = level * cubeSize + cubeSize / 2f;
                        float zPos = startZ + z * (cubeSize + spacing)- totalWidth / 2f+ cubeSize / 2f;

                        //aply the positions
                        cube.transform.position = new Vector3(xPos, yPos, zPos);
                        cube.transform.localScale = Vector3.one * cubeSize;

                        //apply the color
                        Renderer cubeRenderer = cube.GetComponent<Renderer>();
                        cubeRenderer.material.color = levelColor;

                        //parent it :)
                        cube.transform.parent = pyramidParent.transform;
                    }
                }
            }
        }
    }
