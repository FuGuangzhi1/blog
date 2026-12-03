import { JSXElementConstructor, ReactElement } from "react";
import { useRoutes } from "react-router-dom";
import { NotFound } from "../components/404/NotFound";
import { Blog } from "../components/blog/Blog";
import Home from "../components/home/Home";
import Main from "../components/main/Main";
import Creation from "../components/creation/Creation";
import Eggs from "../components/eggs/Eggs";
import WhackAMole from "../components/ikun/WhackAMole";

//  const Main = lazy(() => import("../components/main/Main"))

export default function Route() {
  const element: ReactElement<any, string | JSXElementConstructor<any>> | null =
    useRoutes([
      {
        path: "/",
        element: Home(),
        children: [
          {
            path: "/",
            element: Main(),
          },
          {
            path: "main",
            element: Main(),
          },
          {
            path: "blog",
            element: Blog(),
          },
          {
            path: "creation",
            element: Creation(),
          },
          {
            path: "eggs",
            element: Eggs(),
          },
          {
            path: "whackAMole",
            element: WhackAMole(),
          },
        ],
      },
      { path: "*", element: NotFound() },
    ]);
  return element;
}
