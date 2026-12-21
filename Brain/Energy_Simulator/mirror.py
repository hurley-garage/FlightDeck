class Mirror:

    def __init__(
        self,
        name,
        angle,
        x,
        y,
        step=5
    ):

        self.name = name

        self.angle = angle

        self.step = step

        self.x = x
        self.y = y

        self.efficiency = 0.80


    def describe(self):

        print("Mirror:")
        print(" Name:", self.name)
        print(" Angle:", self.angle)
        print(" Step:", self.step)
        print(
            " Efficiency:",
            self.efficiency * 100,
            "%"
        )