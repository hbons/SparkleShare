//   SparkleShare, a collaboration and sharing tool.
//   Copyright (C) 2010  Hylke Bons <hi@planetpeanut.uk>
//
//   This program is free software: you can redistribute it and/or modify
//   it under the terms of the GNU General Public License as published by
//   the Free Software Foundation, either version 3 of the License, or
//   (at your option) any later version.
//
//   This program is distributed in the hope that it will be useful,
//   but WITHOUT ANY WARRANTY; without even the implied warranty of
//   MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//   GNU General Public License for more details.
//
//   You should have received a copy of the GNU General Public License
//   along with this program. If not, see <http://www.gnu.org/licenses/>.

namespace SparkleShare.UserInterface
{
    public class Bubbles : IBubbles
    {
        public BubblesController Controller { get; } = new BubblesController();

        public Bubbles(IStatusIcon status_icon)
        {
            Controller.ShowBubbleEvent += (title, subtext, image_path) =>
                status_icon.ShowBalloon(title, subtext, image_path);
        }
    }
}
